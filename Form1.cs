using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Windows.Forms;

namespace EInkPhotoMaker
{
    public partial class Form1 : Form
    {
        private List<string> _sourceFiles = new List<string>();
        private int _currentIndex = -1;
        private string _sourceFolder = string.Empty;
        private string _outputFolder = string.Empty;
        private Bitmap OriginalImage = null;
        private List<Bitmap> _tabOutputs;
        // preview mapping fields to map client coords to source image coords
        private double _previewScale = 1.0;
        private int _previewOffsetX = 0;
        private int _previewOffsetY = 0;
        private int _previewSourceWidth = 0;
        private int _previewSourceHeight = 0;

        // crop selection
        private Rectangle _cropRectSource = Rectangle.Empty; // in source image coords
        private Rectangle _cropRectClient = Rectangle.Empty; // in pictureBox client coords
        private bool _isSelecting = false;
        private Point _selectStartClient;
        
        // drag/resize state for crop handles
        private enum DragMode { None, Selecting, Moving, ResizeTL, ResizeTR, ResizeBL, ResizeBR }
        private DragMode _dragMode = DragMode.None;
        private Rectangle _dragStartRect = Rectangle.Empty;
        private Point _dragStartClient;
        private const int HandleSize = 10; // pixels

        private enum DitherAlgorithm { Atkinson, FloydSteinberg, Stucki }

        // Predefined palettes (replace values here with the specific palette you want to use)
        // There is exactly one 6-color and one 7-color palette used by the application.
        private Color[] SixColorPalette = new Color[]
        {
            // TODO: replace these sample colors with your desired 6-color palette values
            Color.FromArgb(0, 0, 0),       // black
            Color.FromArgb(255, 255, 255), // white
            Color.FromArgb(255, 255, 0),    // yellow
            Color.FromArgb(255, 0, 0),     // red
            Color.FromArgb(0, 255, 0),     // green
            Color.FromArgb(0, 0, 255),     // blue
        };

        private Color[] SevenColorPalette = new Color[]
        {
            // TODO: replace these sample colors with your desired 7-color palette values
            Color.FromArgb(0, 0, 0),       // black
            Color.FromArgb(255, 255, 255), // white
            Color.FromArgb(0, 255, 0),     // green
            Color.FromArgb(0, 0, 255),     // blue
            Color.FromArgb(255, 0, 0),     // red
            Color.FromArgb(255, 255, 0),   // yellow
            Color.FromArgb(255, 128, 0)    
        };

        private Color[] ActivePalette = new Color[]{ Color.FromArgb(0, 0, 0), Color.FromArgb(255, 255, 255) };
       
        private DitherAlgorithm ActiveAlgo = DitherAlgorithm.Atkinson;

        public Form1()
        {
            InitializeComponent();

            ActivePalette = SixColorPalette;

            // Wire up event handlers for known controls
            SelectSource.Click += SelectSource_Click;
            NextButton.Click += NextButton_Click;
            BackButton.Click += BackButton_Click;
            SaveImage.Click += SaveImage_Click;

            // Wire SelectOutput if present
            var selectOutputBtn = this.Controls.Find("SelectOutput", true).FirstOrDefault() as Button;
            if (selectOutputBtn != null)
                selectOutputBtn.Click += SelectOutput_Click;

            // We'll render letterboxed previews ourselves so the image always fully fits inside the control
            pictureBox1.SizeMode = PictureBoxSizeMode.Normal;
            
            // Recompute preview when the PictureBox is resized (avoid clipped previews when layout changes)
            pictureBox1.Resize += (s, e) => ApplyPipelineAndDisplay();
            pictureBox1.MouseDown += PictureBox1_MouseDown;
            pictureBox1.MouseMove += PictureBox1_MouseMove;
            pictureBox1.MouseUp += PictureBox1_MouseUp;
            pictureBox1.Paint += PictureBox1_Paint;

            StepTabs.SelectedIndexChanged += StepTabs_SelectedIndexChanged;

            // Populate DitheringMethod ComboBox with DitherAlgorithm enum members
            PopulateDitheringMethodCombo();

            // Reset crop when orientation changes
            LandscapeMode.CheckedChanged += (s, e) => ResetCropForOrientation();
            // Wire color adjustment controls for live preview
            BrightnessOn.CheckedChanged += (s, e) => UpdateColorAdjustmentsPreview();
            BrightnessValue.ValueChanged += (s, e) => UpdateColorAdjustmentsPreview();
            ContrastOn.CheckedChanged += (s, e) => UpdateColorAdjustmentsPreview();
            ContrastValue.ValueChanged += (s, e) => UpdateColorAdjustmentsPreview();
            SaturationOn.CheckedChanged += (s, e) => UpdateColorAdjustmentsPreview();
            SaturationValue.ValueChanged += (s, e) => UpdateColorAdjustmentsPreview();
            GreyscaleButton.CheckedChanged += (s, e) => UpdateColorAdjustmentsPreview();
            ResetColors.Click += (s, e) => ResetColors_Click(s, e);

            // Ensure _tabOutputs is initialized to safe (non-null) bitmaps sized 800x480
            EnsureTabOutputsInitialized();

            // Initialize each entry to a basic 800x480 black bitmap (explicitly)
            for (int i = 0; i < _tabOutputs.Count; i++)
            {
                SetTabOutput(i, CreateSafePlaceholderBitmap(800, 480));
            }

            // Default the color palette selection to "6 Color"
            if (ColorPaletteCombo.Items.Count > 0)
            {
                ColorPaletteCombo.SelectedIndex = 0;
            }

            // Keep everything except the folder pickers disabled until both folders are set
            UpdateControlsEnabledState();
        }

        // Enables the editing/preview controls only once a source folder (with images)
        // and an output folder have both been specified. Only SelectSource and
        // SelectOutput (and their labels) remain enabled before that.
        private void UpdateControlsEnabledState()
        {
            bool ready = !string.IsNullOrEmpty(_sourceFolder)
                         && _sourceFiles != null && _sourceFiles.Count > 0
                         && !string.IsNullOrEmpty(_outputFolder);

            foreach (Control c in this.Controls)
            {
                if (c == SelectSource || c == SelectOutput
                    || c == SourceFolderLabel || c == OutputFolderLabel)
                {
                    c.Enabled = true;
                    continue;
                }

                c.Enabled = ready;
            }
        }

        /// <summary>
        /// Ensure the _tabOutputs list exists and contains a safe bitmap for every tab index.
        /// This prevents null entries and avoids "Parameter is not valid" when bitmaps are used elsewhere.
        /// </summary>
        private void EnsureTabOutputsInitialized()
        {
            int desiredCount = Math.Max(3, (StepTabs?.TabCount).GetValueOrDefault(3)); // at least 3 (crop/color/dither)
            if (_tabOutputs == null || _tabOutputs.Count != desiredCount)
            {
                // dispose any existing entries
                if (_tabOutputs != null)
                {
                    foreach (var b in _tabOutputs)
                        b?.Dispose();
                }

                _tabOutputs = new List<Bitmap>(desiredCount);
                for (int i = 0; i < desiredCount; i++)
                    _tabOutputs.Add(CreateSafePlaceholderBitmap(800, 480));
            }
        }

        /// <summary>
        /// Create a safe placeholder bitmap. Default size 800x480 to match typical target.
        /// </summary>
        private Bitmap CreateSafePlaceholderBitmap(int width = 800, int height = 480)
        {
            var bmp = new Bitmap(Math.Max(1, width), Math.Max(1, height), PixelFormat.Format24bppRgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Black);
            }
            return bmp;
        }

        /// <summary>
        /// Centralized setter for entries in _tabOutputs. Disposes the previous value and
        /// guarantees a non-null valid bitmap is stored (placeholder if bmp is null).
        /// </summary>
        private void SetTabOutput(int index, Bitmap bmp)
        {
            if (index < 0) return;
            EnsureTabOutputsInitialized();
            if (index >= _tabOutputs.Count) return; // ignore out-of-range

            var old = _tabOutputs[index];
            // If provided bmp is same instance as old, do nothing
            if (ReferenceEquals(old, bmp)) return;

            try { old?.Dispose(); } catch { }

            if (bmp != null)
            {
                _tabOutputs[index] = bmp;
            }
            else
            {
                _tabOutputs[index] = CreateSafePlaceholderBitmap(800, 480);
            }
        }

        private void PopulateDitheringMethodCombo()
        {
            try
            {
                var combo = this.Controls.Find("DitheringMethod", true).FirstOrDefault() as ComboBox;
                if (combo == null) return;

                combo.BeginUpdate();
                combo.Items.Clear();

                // Add enum member names
                foreach (var name in Enum.GetNames(typeof(DitherAlgorithm)))
                {
                    combo.Items.Add(name);
                }

                // Optionally, ensure there is a selected item
                if (combo.Items.Count > 0)
                    combo.SelectedIndex = 0;

                // Ensure the SelectedIndexChanged event is wired (designer may already wire it)
                combo.SelectedIndexChanged -= DitheringMethod_SelectedIndexChanged;
                combo.SelectedIndexChanged += DitheringMethod_SelectedIndexChanged;
            }
            catch
            {
                // Swallow errors to avoid startup crash
            }
            finally
            {
                // EndUpdate not strictly necessary if combo is null, but safe to call when present
                var combo = this.Controls.Find("DitheringMethod", true).FirstOrDefault() as ComboBox;
                if (combo != null) combo.EndUpdate();
            }
        }
        private void ResetCropForOrientation()
        {
            // Recompute centered crop rect in source coords to match target aspect
            if (_previewSourceWidth <= 0 || _previewSourceHeight <= 0) return;
            Size targetSize = LandscapeMode.Checked ? new Size(800, 480) : new Size(480, 800);
            double targetAspect = targetSize.Width / (double)targetSize.Height;
            int cw = _previewSourceWidth; int ch = _previewSourceHeight;
            int cropW = cw, cropH = ch;
            double srcAspect = cw / (double)ch;
            if (srcAspect > targetAspect)
            {
                cropW = (int)Math.Round(ch * targetAspect);
            }
            else
            {
                cropH = (int)Math.Round(cw / targetAspect);
            }
            int cx = (cw - cropW) / 2;
            int cy = (ch - cropH) / 2;
            _cropRectSource = new Rectangle(cx, cy, cropW, cropH);
            _cropRectClient = SourceToClientRect(_cropRectSource);
            pictureBox1.Invalidate();
            ApplyPipelineAndDisplay();
        }

        private void StepTabs_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyPipelineAndDisplay();
        }

        private void SelectSource_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = "Select the source folder containing images";
                dlg.ShowNewFolderButton = false;
                if (dlg.ShowDialog() != DialogResult.OK) return;

                var folder = dlg.SelectedPath;

                if (!string.IsNullOrEmpty(_outputFolder) && PathsAreSame(folder, _outputFolder))
                {
                    MessageBox.Show(
                        "The source folder cannot be the same as the output folder.\n\nPlease choose a different source folder.",
                        "Invalid Source Folder", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _sourceFolder = folder;
                SourceFolderLabel.Text = folder;

                var exts = new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tif", ".tiff" };
                try
                {
                    _sourceFiles = Directory.EnumerateFiles(folder)
                        .Where(f => exts.Contains(Path.GetExtension(f).ToLowerInvariant()))
                        .OrderBy(f => f)
                        .ToList();

                    if (_sourceFiles.Count == 0)
                    {
                        _currentIndex = -1;
                        CurrentImageLabel.Text = "Current Image: (no images found)";
                        ClearPicture();
                        MessageBox.Show("No image files were found in the selected folder.", "No Images", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        _currentIndex = 0;
                        LoadCurrentImage();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to read files from folder:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                UpdateControlsEnabledState();
            }
        }

        private void SelectOutput_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = "Select the output folder where final images will be saved";
                dlg.ShowNewFolderButton = true;
                if (dlg.ShowDialog() != DialogResult.OK) return;

                var folder = dlg.SelectedPath;

                if (!string.IsNullOrEmpty(_sourceFolder) && PathsAreSame(folder, _sourceFolder))
                {
                    MessageBox.Show(
                        "The output folder cannot be the same as the source folder.\n\nSource images are read-only and are never modified.",
                        "Invalid Output Folder", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _outputFolder = folder;
                var lbl = this.Controls.Find("OutputFolderLabel", true).FirstOrDefault() as Label;
                if (lbl != null) lbl.Text = _outputFolder;

                UpdateControlsEnabledState();
            }
        }

        private void LoadCurrentImage()
        {
            if (_currentIndex < 0 || _currentIndex >= _sourceFiles.Count)
            {
                ClearPicture();
                CurrentImageLabel.Text = "Current Image: ";
                return;
            }

            var path = _sourceFiles[_currentIndex];
            try
            {
                if (pictureBox1.Image != null)
                {
                    var old = pictureBox1.Image;
                    pictureBox1.Image = null;
                    old.Dispose();
                }

                using (var img = Image.FromFile(path))
                {
                    // Display original as preview, scaled to fit
                    if (OriginalImage != null)
                    {
                        OriginalImage.Dispose();
                    }

                    OriginalImage = new Bitmap(img);
                    SetPictureBoxImage(OriginalImage);

                    // Auto-select orientation (Landscape/Portrait) based on image dimensions and recompute crop
                    try
                    {
                        bool isLandscape = OriginalImage.Width >= OriginalImage.Height;
                        LandscapeMode.Checked = isLandscape;
                        PortraitMode.Checked = !isLandscape;
                        ResetCropForOrientation();
                    }
                    catch
                    {
                        // swallow - keep existing orientation if control missing or other issue
                    }
                }

                CurrentImageLabel.Text = "Current Image: " + Path.GetFileName(path);

                // Initialize all _tabOutputs entries to be a copy of the loaded image
                EnsureTabOutputsInitialized();
                for (int i = 0; i < _tabOutputs.Count; i++)
                {
                    // store a fresh copy
                    SetTabOutput(i, new Bitmap(OriginalImage));
                }

                ApplyPipelineAndDisplay();
            }
            catch (Exception ex)
            {
                CurrentImageLabel.Text = "Current Image: (error loading)";
                MessageBox.Show("Failed to load image:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyPipelineAndDisplay()
        {
            // Ensure _tabOutputs exists and contains valid bitmaps
            EnsureTabOutputsInitialized();

            if (_currentIndex < 0 || _sourceFiles == null || _sourceFiles.Count == 0)
            {
                ClearPicture();
                return;
            }

            Bitmap original;
            try
            {
                using (var tmp = Image.FromFile(_sourceFiles[_currentIndex]))
                {
                    original = new Bitmap(tmp);
                }
            }
            catch
            {
                ClearPicture();
                return;
            }

            try
            {
                Bitmap input = original;
                int targetTab = Math.Max(0, StepTabs.SelectedIndex);
                int steps = Math.Min(_tabOutputs.Count - 1, targetTab);

                for (int step = 0; step <= steps; step++)
                {
                    Bitmap outBmp = ApplyStep(step, input);
                    // replace placeholder with real output via helper
                    SetTabOutput(step, outBmp ?? CreateSafePlaceholderBitmap(800, 480));
                    if (!ReferenceEquals(input, original)) input.Dispose();
                    input = outBmp;
                }

                int sel = StepTabs.SelectedIndex;
                // For the crop tab (index 0) we display the original image with the crop overlay
                // — never the result of the crop/resizing operation. Other tabs show their pipeline output.
                if (sel == 0)
                {
                    SetPictureBoxImage(new Bitmap(original));
                }
                else
                {
                    Bitmap toDisplay = null;
                    if (sel >= 0 && sel < _tabOutputs.Count)
                        toDisplay = _tabOutputs[sel];

                    if (toDisplay != null)
                        SetPictureBoxImage(new Bitmap(toDisplay));
                    else
                        SetPictureBoxImage(new Bitmap(original));
                }
            }
            finally
            {
                original.Dispose();
            }
        }

        private Bitmap ApplyStep(int stepIndex, Bitmap input)
        {
            switch (stepIndex)
            {
                case 0: return ApplyCropStep(input);
                case 1: return ApplyColorAdjustmentsStep(input);
                case 2: return ApplyDitherStep(input);
                default: return new Bitmap(input);
            }
        }

        private Bitmap ApplyCropStep(Bitmap input)
        {
            // Determine target size based on orientation selection
            int targetW = LandscapeMode.Checked ? 800 : 480;
            int targetH = LandscapeMode.Checked ? 480 : 800;

            Rectangle srcRect = _cropRectSource;

            // If no user selection, compute a centered crop matching the target aspect
            if (srcRect.IsEmpty || srcRect.Width <= 0 || srcRect.Height <= 0)
            {
                double targetAspect = targetW / (double)targetH;
                int cw = input.Width, ch = input.Height;
                int cropW = cw, cropH = ch;
                double srcAspect = cw / (double)ch;
                if (srcAspect > targetAspect)
                {
                    cropW = (int)Math.Round(ch * targetAspect);
                }
                else
                {
                    cropH = (int)Math.Round(cw / targetAspect);
                }
                int cx = (cw - cropW) / 2;
                int cy = (ch - cropH) / 2;
                srcRect = new Rectangle(cx, cy, cropW, cropH);
            }

            // Ensure srcRect is within input bounds
            Rectangle bounds = new Rectangle(0, 0, input.Width, input.Height);
            srcRect.Intersect(bounds);
            if (srcRect.Width <= 0 || srcRect.Height <= 0)
            {
                // fallback to scaled input
                return new Bitmap(input);
            }

            // Create target bitmap with 24bpp (matching save format)
            var result = new Bitmap(targetW, targetH, PixelFormat.Format24bppRgb);
            using (var g = Graphics.FromImage(result))
            {
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;

                g.DrawImage(input, new Rectangle(0, 0, targetW, targetH), srcRect, GraphicsUnit.Pixel);
            }

            return result;
        }

        private Bitmap ApplyColorAdjustmentsStep(Bitmap input)
        {
            Bitmap current = new Bitmap(input);

            float brightness = 0f;
            float contrast = 1f;
            float saturation = 1f;
            bool greyscale = GreyscaleButton.Checked;

            if (BrightnessOn.Checked) brightness = Convert.ToSingle(BrightnessValue.Value) / 100f;
            if (ContrastOn.Checked) contrast = 1f + (Convert.ToSingle(ContrastValue.Value) / 100f);
            if (SaturationOn.Checked) saturation = 1f + (Convert.ToSingle(SaturationValue.Value) / 100f);

            if (Math.Abs(contrast - 1f) > 0.0001f || Math.Abs(brightness) > 0.0001f)
            {
                using (var tmp = new Bitmap(current.Width, current.Height, PixelFormat.Format24bppRgb))
                using (var g = Graphics.FromImage(tmp))
                using (var ia = new ImageAttributes())
                {
                    ia.SetColorMatrix(CreateContrastBrightnessMatrix(contrast, brightness));
                    g.DrawImage(current, new Rectangle(0, 0, tmp.Width, tmp.Height), 0, 0, current.Width, current.Height, GraphicsUnit.Pixel, ia);
                    current.Dispose();
                    current = new Bitmap(tmp);
                }
            }

            if (Math.Abs(saturation - 1f) > 0.0001f && !greyscale)
            {
                using (var tmp = new Bitmap(current.Width, current.Height, PixelFormat.Format24bppRgb))
                using (var g = Graphics.FromImage(tmp))
                using (var ia = new ImageAttributes())
                {
                    ia.SetColorMatrix(CreateSaturationMatrix(saturation));
                    g.DrawImage(current, new Rectangle(0, 0, tmp.Width, tmp.Height), 0, 0, current.Width, current.Height, GraphicsUnit.Pixel, ia);
                    current.Dispose();
                    current = new Bitmap(tmp);
                }
            }

            if (greyscale)
            {
                using (var tmp = new Bitmap(current.Width, current.Height, PixelFormat.Format24bppRgb))
                using (var g = Graphics.FromImage(tmp))
                using (var ia = new ImageAttributes())
                {
                    ia.SetColorMatrix(CreateGreyscaleMatrix());
                    g.DrawImage(current, new Rectangle(0, 0, tmp.Width, tmp.Height), 0, 0, current.Width, current.Height, GraphicsUnit.Pixel, ia);
                    current.Dispose();
                    current = new Bitmap(tmp);
                }
            }

            return current;
        }

        private ColorMatrix CreateContrastBrightnessMatrix(float contrast, float brightness)
        {
            float c = contrast; float b = brightness;
            float[][] m = new float[] []
            {
                new float[] { c, 0, 0, 0, 0 },
                new float[] { 0, c, 0, 0, 0 },
                new float[] { 0, 0, c, 0, 0 },
                new float[] { 0, 0, 0, 1, 0 },
                new float[] { b, b, b, 0, 1 }
            };
            return new ColorMatrix(m);
        }

        private ColorMatrix CreateSaturationMatrix(float saturation)
        {
            float lumR = 0.3086f, lumG = 0.6094f, lumB = 0.0820f;
            float s = saturation;
            float ir = (1 - s) * lumR;
            float ig = (1 - s) * lumG;
            float ib = (1 - s) * lumB;
            float[][] m = new float[] []
            {
                new float[] { ir + s, ig, ib, 0, 0 },
                new float[] { ir, ig + s, ib, 0, 0 },
                new float[] { ir, ig, ib + s, 0, 0 },
                new float[] { 0, 0, 0, 1, 0 },
                new float[] { 0, 0, 0, 0, 1 }
            };
            return new ColorMatrix(m);
        }

        private ColorMatrix CreateGreyscaleMatrix()
        {
            float[][] m = new float[] []
            {
                new float[] { 0.299f, 0.299f, 0.299f, 0, 0 },
                new float[] { 0.587f, 0.587f, 0.587f, 0, 0 },
                new float[] { 0.114f, 0.114f, 0.114f, 0, 0 },
                new float[] { 0, 0, 0, 1, 0 },
                new float[] { 0, 0, 0, 0, 1 }
            };
            return new ColorMatrix(m);
        }

        private Bitmap ApplyDitherStep(Bitmap input)
        {
            return ApplyDitherOptions(input);
        }

        private void SetPictureBoxImage(Bitmap source)
        {
            // Dispose previous image
            if (pictureBox1.Image != null)
            {
                var old = pictureBox1.Image;
                pictureBox1.Image = null;
                old.Dispose();
            }

            if (source == null)
            {
                pictureBox1.Image = null;
                return;
            }

            // Create a preview bitmap the same size as the PictureBox client area
            int pw = Math.Max(1, pictureBox1.ClientSize.Width);
            int ph = Math.Max(1, pictureBox1.ClientSize.Height);

            int sw = source.Width;
            int sh = source.Height;

            double scale = Math.Min(pw / (double)sw, ph / (double)sh);
            int dw = Math.Max(1, (int)Math.Round(sw * scale));
            int dh = Math.Max(1, (int)Math.Round(sh * scale));

            var preview = new Bitmap(pw, ph, PixelFormat.Format24bppRgb);
            using (var g = Graphics.FromImage(preview))
            {
                // Fill background (letterbox) with black
                g.Clear(Color.Black);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;

                int x = (pw - dw) / 2;
                int y = (ph - dh) / 2;
                g.DrawImage(source, new Rectangle(x, y, dw, dh));
            }

            pictureBox1.Image = preview;
            // Do not dispose source here; caller manages its lifetime
            // compute preview mapping: scale and offset used when drawing preview
            _previewSourceWidth = source.Width;
            _previewSourceHeight = source.Height;
            _previewScale = (double)dw / source.Width; // scale from source -> client
            _previewOffsetX = (pw - dw) / 2;
            _previewOffsetY = (ph - dh) / 2;

            // initialize crop rect to centered box with correct aspect and size if empty
            if (_cropRectSource.IsEmpty)
            {
                Size targetSize = LandscapeMode.Checked ? new Size(800, 480) : new Size(480, 800);
                double targetAspect = targetSize.Width / (double)targetSize.Height;
                int cw = source.Width; int ch = source.Height;
                int cropW = cw; int cropH = ch;
                double srcAspect = cw / (double)ch;
                if (srcAspect > targetAspect)
                {
                    cropW = (int)(ch * targetAspect);
                }
                else
                {
                    cropH = (int)(cw / targetAspect);
                }
                int cx = (cw - cropW) / 2;
                int cy = (ch - cropH) / 2;
                _cropRectSource = new Rectangle(cx, cy, cropW, cropH);
                _cropRectClient = SourceToClientRect(_cropRectSource);
            }
        }

        private Rectangle SourceToClientRect(Rectangle src)
        {
            int x = _previewOffsetX + (int)Math.Round(src.X * _previewScale);
            int y = _previewOffsetY + (int)Math.Round(src.Y * _previewScale);
            int w = Math.Max(1, (int)Math.Round(src.Width * _previewScale));
            int h = Math.Max(1, (int)Math.Round(src.Height * _previewScale));
            return new Rectangle(x, y, w, h);
        }

        private Rectangle ClientToSourceRect(Rectangle client)
        {
            int sx = (int)Math.Round((client.X - _previewOffsetX) / _previewScale);
            int sy = (int)Math.Round((client.Y - _previewOffsetY) / _previewScale);
            int sw = Math.Max(1, (int)Math.Round(client.Width / _previewScale));
            int sh = Math.Max(1, (int)Math.Round(client.Height / _previewScale));
            return new Rectangle(sx, sy, sw, sh);
        }

        private void PictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (StepTabs.SelectedIndex != 0) return; // only active on crop tab
            if (e.Button != MouseButtons.Left) return;
            // If there's an existing crop rect, check if user clicked a corner handle first (handles may lie slightly outside the rect)
            if (_cropRectClient != Rectangle.Empty)
            {
                // check corner handles first
                var hit = HitTestCorner(e.Location);
                if (hit != DragMode.None)
                {
                    _dragMode = hit;
                    _dragStartClient = e.Location;
                    _dragStartRect = _cropRectClient;
                    _isSelecting = false;
                    return;
                }

                // if clicked inside the rect, start move
                if (_cropRectClient.Contains(e.Location))
                {
                    _dragMode = DragMode.Moving;
                    _dragStartClient = e.Location;
                    _dragStartRect = _cropRectClient;
                    _isSelecting = false;
                    return;
                }
            }

            // begin new selection
            _dragMode = DragMode.Selecting;
            _isSelecting = true;
            _selectStartClient = e.Location;
            _cropRectClient = new Rectangle(e.Location, Size.Empty);
            pictureBox1.Invalidate();
        }

        private void PictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (StepTabs.SelectedIndex != 0) { pictureBox1.Cursor = Cursors.Default; return; }
            // update cursor when hovering (only when not actively dragging)
            if (_dragMode == DragMode.None && !_isSelecting)
            {
                var hover = HitTestCorner(e.Location);
                if (hover == DragMode.ResizeTL || hover == DragMode.ResizeBR || hover == DragMode.ResizeTR || hover == DragMode.ResizeBL)
                {
                    // diagonal resize
                    pictureBox1.Cursor = Cursors.SizeNWSE;
                }
                else if (_cropRectClient.Contains(e.Location))
                {
                    pictureBox1.Cursor = Cursors.SizeAll;
                }
                else
                {
                    pictureBox1.Cursor = Cursors.Default;
                }
            }

            if (_dragMode == DragMode.Selecting && _isSelecting)
            {
                // create client rect from start to current, enforce aspect ratio
                Rectangle r = new Rectangle(Math.Min(_selectStartClient.X, e.X), Math.Min(_selectStartClient.Y, e.Y), Math.Abs(e.X - _selectStartClient.X), Math.Abs(e.Y - _selectStartClient.Y));
                // enforce target aspect
                Size target = LandscapeMode.Checked ? new Size(800, 480) : new Size(480, 800);
                double targetAspect = target.Width / (double)target.Height;
                double currentAspect = r.Width / (double)Math.Max(1, r.Height);
                if (currentAspect > targetAspect)
                {
                    // too wide -> adjust width
                    int newW = (int)Math.Round(r.Height * targetAspect);
                    if (e.X < _selectStartClient.X) r.X = _selectStartClient.X - newW;
                    r.Width = newW;
                }
                else
                {
                    // too tall -> adjust height
                    int newH = (int)Math.Round(r.Width / targetAspect);
                    if (e.Y < _selectStartClient.Y) r.Y = _selectStartClient.Y - newH;
                    r.Height = newH;
                }
                _cropRectClient = ClampRectToPreview(r);
                pictureBox1.Invalidate();
                return;
            }

            if (_dragMode == DragMode.Moving)
            {
                var deltaX = e.X - _dragStartClient.X;
                var deltaY = e.Y - _dragStartClient.Y;
                var r = _dragStartRect;
                r.X += deltaX; r.Y += deltaY;
                _cropRectClient = ClampRectToPreview(r);
                pictureBox1.Invalidate();
                return;
            }

            if (_dragMode == DragMode.ResizeTL || _dragMode == DragMode.ResizeTR || _dragMode == DragMode.ResizeBL || _dragMode == DragMode.ResizeBR)
            {
                // maintain aspect ratio while resizing from a corner
                Size target = LandscapeMode.Checked ? new Size(800, 480) : new Size(480, 800);
                double targetAspect = target.Width / (double)target.Height;

                int fx = 0, fy = 0; // fixed corner coords
                if (_dragMode == DragMode.ResizeTL) { fx = _dragStartRect.Right; fy = _dragStartRect.Bottom; }
                if (_dragMode == DragMode.ResizeTR) { fx = _dragStartRect.Left; fy = _dragStartRect.Bottom; }
                if (_dragMode == DragMode.ResizeBL) { fx = _dragStartRect.Right; fy = _dragStartRect.Top; }
                if (_dragMode == DragMode.ResizeBR) { fx = _dragStartRect.Left; fy = _dragStartRect.Top; }

                int newW = Math.Abs(fx - e.X);
                int newH = (int)Math.Round(newW / targetAspect);

                // If vertical movement is larger, derive width from height instead
                int altH = Math.Abs(fy - e.Y);
                int altW = (int)Math.Round(altH * targetAspect);
                if (altH > newH)
                {
                    newH = altH;
                    newW = altW;
                }

                Rectangle r = Rectangle.Empty;
                if (_dragMode == DragMode.ResizeTL)
                {
                    r = new Rectangle(fx - newW, fy - newH, newW, newH);
                }
                else if (_dragMode == DragMode.ResizeTR)
                {
                    r = new Rectangle(fx, fy - newH, newW, newH);
                }
                else if (_dragMode == DragMode.ResizeBL)
                {
                    r = new Rectangle(fx - newW, fy, newW, newH);
                }
                else if (_dragMode == DragMode.ResizeBR)
                {
                    r = new Rectangle(fx, fy, newW, newH);
                }

                _cropRectClient = ClampRectToPreview(r);
                pictureBox1.Invalidate();
                return;
            }
        }

        private void PictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (_dragMode == DragMode.None) return;
            // finish any drag or selection
            _isSelecting = false;
            _dragMode = DragMode.None;
            // convert client rect to source rect and store
            _cropRectSource = ClientToSourceRect(_cropRectClient);
            // ensure source rect inside bounds
            _cropRectSource.Intersect(new Rectangle(0, 0, _previewSourceWidth, _previewSourceHeight));
            _cropRectClient = SourceToClientRect(_cropRectSource);
            pictureBox1.Invalidate();
            // recompute pipeline so next tabs use this crop
            ApplyPipelineAndDisplay();
        }

        private void PictureBox1_Paint(object sender, PaintEventArgs e)
        {
            if (StepTabs.SelectedIndex != 0) return;
            if (_cropRectClient != Rectangle.Empty)
            {
                using (var pen = new Pen(Color.Yellow, 2))
                {
                    pen.DashStyle = DashStyle.Dash;
                    e.Graphics.DrawRectangle(pen, _cropRectClient);
                }
                // draw corner handles
                var handles = GetHandleRects(_cropRectClient);
                using (var fill = new SolidBrush(Color.Yellow))
                using (var border = new Pen(Color.Black, 1))
                {
                    foreach (var hr in handles)
                    {
                        e.Graphics.FillRectangle(fill, hr);
                        e.Graphics.DrawRectangle(border, hr);
                    }
                }
            }
        }

        private Rectangle[] GetHandleRects(Rectangle r)
        {
            int hs = HandleSize;
            int half = hs / 2;
            var tl = new Rectangle(r.Left - half, r.Top - half, hs, hs);
            var tr = new Rectangle(r.Right - half, r.Top - half, hs, hs);
            var bl = new Rectangle(r.Left - half, r.Bottom - half, hs, hs);
            var br = new Rectangle(r.Right - half, r.Bottom - half, hs, hs);
            return new[] { tl, tr, bl, br };
        }

        private DragMode HitTestCorner(Point p)
        {
            if (_cropRectClient == Rectangle.Empty) return DragMode.None;
            var handles = GetHandleRects(_cropRectClient);
            // Inflate hit area a bit so clicking near a handle still counts
            for (int i = 0; i < handles.Length; i++) handles[i].Inflate(4, 4);
            if (handles[0].Contains(p)) return DragMode.ResizeTL;
            if (handles[1].Contains(p)) return DragMode.ResizeTR;
            if (handles[2].Contains(p)) return DragMode.ResizeBL;
            if (handles[3].Contains(p)) return DragMode.ResizeBR;
            return DragMode.None;
        }

        private Rectangle ClampRectToPreview(Rectangle r)
        {
            // Compute preview area in client coords
            int pw = Math.Max(1, pictureBox1.ClientSize.Width);
            int ph = Math.Max(1, pictureBox1.ClientSize.Height);
            int previewW = (int)Math.Max(1, Math.Round(_previewSourceWidth * _previewScale));
            int previewH = (int)Math.Max(1, Math.Round(_previewSourceHeight * _previewScale));
            var previewArea = new Rectangle(_previewOffsetX, _previewOffsetY, previewW, previewH);

            // Enforce target aspect
            Size targetSize = LandscapeMode.Checked ? new Size(800, 480) : new Size(480, 800);
            double targetAspect = targetSize.Width / (double)targetSize.Height;

            int maxW = previewArea.Width;
            int maxH = previewArea.Height;

            // First clamp to maximums
            if (r.Width > maxW) r.Width = maxW;
            if (r.Height > maxH) r.Height = maxH;

            // Compute size that matches target aspect and fits within maxW/maxH
            int newW = r.Width;
            int newH = (int)Math.Max(1, Math.Round(newW / targetAspect));
            if (newH > maxH)
            {
                newH = maxH;
                newW = (int)Math.Max(1, Math.Round(newH * targetAspect));
            }

            // Apply new size
            r.Width = Math.Max(1, Math.Min(newW, maxW));
            r.Height = Math.Max(1, Math.Min(newH, maxH));

            // Position rect while trying to preserve anchor for resize operations
            if (_dragMode == DragMode.ResizeTL)
            {
                int anchorX = _dragStartRect.Right;
                int anchorY = _dragStartRect.Bottom;
                r.X = anchorX - r.Width;
                r.Y = anchorY - r.Height;
            }
            else if (_dragMode == DragMode.ResizeTR)
            {
                int anchorX = _dragStartRect.Left;
                int anchorY = _dragStartRect.Bottom;
                r.X = anchorX;
                r.Y = anchorY - r.Height;
            }
            else if (_dragMode == DragMode.ResizeBL)
            {
                int anchorX = _dragStartRect.Right;
                int anchorY = _dragStartRect.Top;
                r.X = anchorX - r.Width;
                r.Y = anchorY;
            }
            else if (_dragMode == DragMode.ResizeBR)
            {
                int anchorX = _dragStartRect.Left;
                int anchorY = _dragStartRect.Top;
                r.X = anchorX;
                r.Y = anchorY;
            }

            // Finally clamp position into preview area
            if (r.X < previewArea.Left) r.X = previewArea.Left;
            if (r.Y < previewArea.Top) r.Y = previewArea.Top;
            if (r.Right > previewArea.Right) r.X = previewArea.Right - r.Width;
            if (r.Bottom > previewArea.Bottom) r.Y = previewArea.Bottom - r.Height;

            return r;
        }

        private void NextButton_Click(object sender, EventArgs e)
        {
            if (_sourceFiles == null || _sourceFiles.Count == 0) return;
            if (_currentIndex < _sourceFiles.Count - 1) { _currentIndex++; LoadCurrentImage(); }
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            if (_sourceFiles == null || _sourceFiles.Count == 0) return;
            if (_currentIndex > 0) { _currentIndex--; LoadCurrentImage(); }
        }

        private void SaveImage_Click(object sender, EventArgs e)
        {
            if (_currentIndex < 0 || _sourceFiles == null || _sourceFiles.Count == 0)
            {
                MessageBox.Show("There is no current image to save.", "No Image", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int sel = StepTabs.SelectedIndex;
            Bitmap toSave = null;

            // Try to use existing computed output for the selected tab
            if (_tabOutputs != null && sel >= 0 && sel < _tabOutputs.Count && _tabOutputs[sel] != null)
            {
                try 
                {                     
                    toSave = new Bitmap(_tabOutputs[sel]);
                }
                catch { toSave = null; }
            }

            // If not available, regenerate pipeline up to the selected step
            if (toSave == null)
            {
                ApplyPipelineAndDisplay();
                if (_tabOutputs != null && sel >= 0 && sel < _tabOutputs.Count && _tabOutputs[sel] != null)
                {
                    toSave = new Bitmap(_tabOutputs[sel]);
                }
            }

            if (toSave == null)
            {
                MessageBox.Show("No image available to save.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            // Determine target size (always 24bpp BMP of expected dimensions)
            int targetW = LandscapeMode.Checked ? 800 : 480;
            int targetH = LandscapeMode.Checked ? 480 : 800;

            // Prepare output filename derived from the source image name
            var srcName = Path.GetFileNameWithoutExtension(_sourceFiles[_currentIndex]);
            string sanitized = SanitizeFileName(srcName, 32);
            if (string.IsNullOrEmpty(sanitized)) sanitized = "image";

            // An output folder must be chosen before saving; source images are never written back
            if (string.IsNullOrEmpty(_outputFolder))
            {
                MessageBox.Show(
                    "Please choose an output folder using \"Select Output Folder\" before saving.",
                    "No Output Folder", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SelectOutput_Click(sender, e);
                if (string.IsNullOrEmpty(_outputFolder))
                {
                    toSave.Dispose();
                    return;
                }
            }

            // Never write into the source folder
            if (PathsAreSame(_outputFolder, _sourceFolder))
            {
                MessageBox.Show(
                    "The output folder is the same as the source folder. Source images are read-only and cannot be overwritten.\n\nPlease choose a different output folder.",
                    "Invalid Output Folder", MessageBoxButtons.OK, MessageBoxIcon.Error);
                toSave.Dispose();
                return;
            }

            string dest = Path.Combine(_outputFolder, sanitized + ".bmp");

            // Confirm before overwriting an existing file in the output folder
            if (File.Exists(dest))
            {
                var answer = MessageBox.Show(
                    "A file named \"" + Path.GetFileName(dest) + "\" already exists in the output folder.\n\nDo you want to overwrite it?",
                    "Overwrite Existing File?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                if (answer != DialogResult.Yes)
                {
                    toSave.Dispose();
                    return;
                }
            }

            try
            {
                if (!Directory.Exists(_outputFolder))
                {
                    Directory.CreateDirectory(_outputFolder);
                }

                using (var bmp24 = new Bitmap(targetW, targetH, PixelFormat.Format24bppRgb))
                using (var g = Graphics.FromImage(bmp24))
                {
                    g.Clear(Color.Black);
                    g.CompositingQuality = CompositingQuality.HighQuality;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = HighQualitySmoothingMode();
                    g.DrawImage(toSave, new Rectangle(0, 0, bmp24.Width, bmp24.Height));
                    bmp24.Save(dest, ImageFormat.Bmp);
                }

                MessageBox.Show("Saved image to: " + dest, "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Advance to the next source image, if there is one
                if (_currentIndex < _sourceFiles.Count - 1)
                {
                    _currentIndex++;
                    LoadCurrentImage();
                }
                else
                {
                    MessageBox.Show("This was the last image in the source folder.", "No More Images", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save image:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                toSave.Dispose();
            }
        }

        // Compares two folder paths for equality, normalizing separators and ignoring case (Windows)
        private static bool PathsAreSame(string a, string b)
        {
            if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return false;
            try
            {
                var fa = Path.GetFullPath(a).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                var fb = Path.GetFullPath(b).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                return string.Equals(fa, fb, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
            }
        }

        // helper to avoid repeating the enum member name in Graphics.SmoothingMode assignment
        private static System.Drawing.Drawing2D.SmoothingMode HighQualitySmoothingMode()
        {
            return System.Drawing.Drawing2D.SmoothingMode.HighQuality;
        }

        private void ClearPicture()
        {
            if (pictureBox1.Image != null)
            {
                var old = pictureBox1.Image; pictureBox1.Image = null; old.Dispose();
            }
            if (_tabOutputs != null)
            {
                for (int i = 0; i < _tabOutputs.Count; i++)
                {
                    // replace each with placeholder via helper
                    SetTabOutput(i, CreateSafePlaceholderBitmap(800, 480));
                }
            }
            else
            {
                EnsureTabOutputsInitialized();
            }
        }

        private string SanitizeFileName(string input, int maxLength)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            var sb = new StringBuilder();
            foreach (var ch in input)
            {
                if (char.IsLetterOrDigit(ch) || ch == '_' || ch == '-') sb.Append(ch);
                else sb.Append('_');
                if (sb.Length >= maxLength) break;
            }
            var result = sb.ToString().Trim('_', '-');
            if (string.IsNullOrEmpty(result)) result = sb.ToString();
            return result;
        }

        private Bitmap GetBaseForColorAdjustments()
        {
            if (_currentIndex < 0 || _sourceFiles == null || _sourceFiles.Count == 0) return null;
            // Prefer existing computed crop output
            if (_tabOutputs != null && _tabOutputs.Count > 0 && _tabOutputs[0] != null)
            {
                try
                {
                    return new Bitmap(_tabOutputs[0]);
                }
                catch
                {
                    // If the stored bitmap was disposed or invalid, fall back to recomputing from source
                }
            }

            // Otherwise compute from original file
            try
            {
                using (var tmp = Image.FromFile(_sourceFiles[_currentIndex]))
                using (var orig = new Bitmap(tmp))
                {
                    var cropped = ApplyCropStep(orig);
                    return cropped; // already a new Bitmap
                }
            }
            catch
            {
                return null;
            }
        }

        private void UpdateColorAdjustmentsPreview()
        {
            // Ensure there is a source image
            if (_currentIndex < 0 || _sourceFiles == null || _sourceFiles.Count == 0) return;

            Bitmap baseBmp = null;
            try
            {
                baseBmp = GetBaseForColorAdjustments();
                if (baseBmp == null) return;

                // Ensure _tabOutputs exists
                EnsureTabOutputsInitialized();

                var adjusted = ApplyColorAdjustmentsStep(baseBmp);
                SetTabOutput(1, adjusted ?? CreateSafePlaceholderBitmap(800, 480));

                // If color tab is selected, display it
                if (StepTabs.SelectedIndex == 1)
                {
                    SetPictureBoxImage(new Bitmap(_tabOutputs[1]));
                }
            }
            catch (Exception ex)
            {
                // Prevent UI crash; show minimal error and abort update
                MessageBox.Show("Failed to update color preview: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (baseBmp != null) baseBmp.Dispose();
            }
        }

        private void ResetColors_Click(object sender, EventArgs e)
        {
            // Reset UI controls to defaults
            BrightnessOn.Checked = false;
            BrightnessValue.Value = 0;
            ContrastOn.Checked = false;
            ContrastValue.Value = 0;
            SaturationOn.Checked = false;
            SaturationValue.Value = 0;
            GreyscaleButton.Checked = false;

            // Revert _tabOutputs[1] to a copy of step 0
            EnsureTabOutputsInitialized();
            Bitmap baseBmp = GetBaseForColorAdjustments();
            if (baseBmp == null) return;
            try
            {
                SetTabOutput(1, new Bitmap(baseBmp));
                if (StepTabs.SelectedIndex == 1)
                {
                    SetPictureBoxImage(new Bitmap(_tabOutputs[1]));
                }
            }
            finally
            {
                baseBmp.Dispose();
            }
        }

        private Bitmap DitherImage(Bitmap currentImage, DitherAlgorithm algorithm, Color[] palette)
        {
            if (currentImage == null)
            {
                MessageBox.Show("No image loaded.", "No Image", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            int w = currentImage.Width;
            int h = currentImage.Height;

            // Working buffers with error accumulation
            double[,] rbuf = new double[h, w];
            double[,] gbuf = new double[h, w];
            double[,] bbuf = new double[h, w];

            // Initialize buffers from source image
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    Color c = currentImage.GetPixel(x, y);
                    rbuf[y, x] = c.R;
                    gbuf[y, x] = c.G;
                    bbuf[y, x] = c.B;
                }
            }

            Bitmap result = new Bitmap(w, h, PixelFormat.Format24bppRgb);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int oldR = ClampToByte(rbuf[y, x]);
                    int oldG = ClampToByte(gbuf[y, x]);
                    int oldB = ClampToByte(bbuf[y, x]);

                    Color nearest = FindNearestPaletteColor(oldR, oldG, oldB, palette);
                    result.SetPixel(x, y, nearest);

                    double errR = oldR - nearest.R;
                    double errG = oldG - nearest.G;
                    double errB = oldB - nearest.B;

                    if (algorithm == DitherAlgorithm.Atkinson)
                    {
                        // distribute error with Atkinson kernel (1/8 to six neighbors)
                        DistributeError(rbuf, gbuf, bbuf, x + 1, y    , errR, errG, errB, 1.0/8);
                        DistributeError(rbuf, gbuf, bbuf, x + 2, y    , errR, errG, errB, 1.0/8);
                        DistributeError(rbuf, gbuf, bbuf, x - 1, y + 1, errR, errG, errB, 1.0/8);
                        DistributeError(rbuf, gbuf, bbuf, x    , y + 1, errR, errG, errB, 1.0/8);
                        DistributeError(rbuf, gbuf, bbuf, x + 1, y + 1, errR, errG, errB, 1.0/8);
                        DistributeError(rbuf, gbuf, bbuf, x    , y + 2, errR, errG, errB, 1.0/8);
                    }
                    else if (algorithm == DitherAlgorithm.FloydSteinberg)
                    {
                        // FS kernel
                        DistributeError(rbuf, gbuf, bbuf, x + 1, y    , errR, errG, errB, 7.0/16);
                        DistributeError(rbuf, gbuf, bbuf, x - 1, y + 1, errR, errG, errB, 3.0/16);
                        DistributeError(rbuf, gbuf, bbuf, x    , y + 1, errR, errG, errB, 5.0/16);
                        DistributeError(rbuf, gbuf, bbuf, x + 1, y + 1, errR, errG, errB, 1.0/16);
                    }
                    else // Stucki
                    {
                        // Stucki kernel (divisor 42)
                        DistributeError(rbuf, gbuf, bbuf, x + 1, y    , errR, errG, errB, 8.0/42);
                        DistributeError(rbuf, gbuf, bbuf, x + 2, y    , errR, errG, errB, 4.0/42);

                        DistributeError(rbuf, gbuf, bbuf, x - 2, y + 1, errR, errG, errB, 2.0/42);
                        DistributeError(rbuf, gbuf, bbuf, x - 1, y + 1, errR, errG, errB, 4.0/42);
                        DistributeError(rbuf, gbuf, bbuf, x    , y + 1, errR, errG, errB, 8.0/42);
                        DistributeError(rbuf, gbuf, bbuf, x + 1, y + 1, errR, errG, errB, 4.0/42);
                        DistributeError(rbuf, gbuf, bbuf, x + 2, y + 1, errR, errG, errB, 2.0/42);

                        DistributeError(rbuf, gbuf, bbuf, x - 2, y + 2, errR, errG, errB, 1.0/42);
                        DistributeError(rbuf, gbuf, bbuf, x - 1, y + 2, errR, errG, errB, 2.0/42);
                        DistributeError(rbuf, gbuf, bbuf, x    , y + 2, errR, errG, errB, 4.0/42);
                        DistributeError(rbuf, gbuf, bbuf, x + 1, y + 2, errR, errG, errB, 2.0/42);
                        DistributeError(rbuf, gbuf, bbuf, x + 2, y + 2, errR, errG, errB, 1.0/42);
                    }
                }
            }

            return result;
        }

        private static void DistributeError(double[,] rbuf, double[,] gbuf, double[,] bbuf, int x, int y, double errR, double errG, double errB, double factor)
        {
            int h = rbuf.GetLength(0);
            int w = rbuf.GetLength(1);
            if (x < 0 || x >= w || y < 0 || y >= h) return;
            rbuf[y, x] += errR * factor;
            gbuf[y, x] += errG * factor;
            bbuf[y, x] += errB * factor;
        }

        private static int ClampToByte(double v)
        {
            if (v < 0) return 0;
            if (v > 255) return 255;
            return (int)Math.Round(v);
        }

        private static int FindNearestPaletteColorIndex(int r, int g, int b, Color[] palette)
        {
            double bestDist = double.MaxValue;
            int best = 0;
            for (int i = 0; i < palette.Length; i++)
            {
                Color pc = palette[i];
                double dr = r - pc.R;
                double dg = g - pc.G;
                double db = b - pc.B;
                double dist = dr * dr + dg * dg + db * db;
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = i;
                }
            }
            return best;
        }

        private static Color FindNearestPaletteColor(int r, int g, int b, Color[] palette)
        {
            int bestIndex = FindNearestPaletteColorIndex(r,g,b,palette);

            return palette[bestIndex];
        }

        private Bitmap ApplyDitherOptions(Bitmap inputForDither)
        {
            // Always create a safe working copy (so we control disposal)
            Bitmap working = null;
            try
            {
                if (inputForDither != null)
                {
                    working = new Bitmap(inputForDither);
                }
                else
                {
                    // Prefer color-adjusted output if available
                    if (_tabOutputs != null && _tabOutputs.Count > 1 && _tabOutputs[1] != null)
                    {
                        try { working = new Bitmap(_tabOutputs[1]); }
                        catch { working = null; }
                    }

                    if (working == null)
                    {
                        Bitmap baseBmp = GetBaseForColorAdjustments();
                        if (baseBmp == null)
                        {
                            // safe placeholder sized for common target
                            working = CreateSafePlaceholderBitmap(800, 480);
                        }
                        else
                        {
                            try
                            {
                                working = ApplyColorAdjustmentsStep(baseBmp);
                            }
                            finally
                            {
                                baseBmp.Dispose();
                            }
                        }
                    }
                }

                if (working == null) working = CreateSafePlaceholderBitmap(800, 480);

                // Ensure _tabOutputs exists
                EnsureTabOutputsInitialized();

                // Run dither & store result
                var dithered = DitherImage(working, ActiveAlgo, ActivePalette);
                SetTabOutput(2, dithered ?? new Bitmap(working));

                if (StepTabs.SelectedIndex == 2 && _tabOutputs[2] != null)
                {
                    SetPictureBoxImage(new Bitmap(_tabOutputs[2]));
                }

                return dithered;
            }
            finally
            {
                working?.Dispose();
            }
        }

        private void DitheringMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
             // Try to get the ComboBox from the sender
            var combo = sender as ComboBox;

            // If sender isn't the ComboBox (e.g., event wired manually), try to find it by name
            if (combo == null)
            {
                combo = this.Controls.Find("DitheringMethod", true).FirstOrDefault() as ComboBox;
            }

            // Get selected index (fallback to -1)
            int selectedIndex = combo?.SelectedIndex ?? -1;

            // Validate index and map to enum member by casting
            ActiveAlgo = DitherAlgorithm.Atkinson; // default
            if (selectedIndex >= 0)
            {
                var enumValues = Enum.GetValues(typeof(DitherAlgorithm));
                if (selectedIndex < enumValues.Length)
                {
                    ActiveAlgo = (DitherAlgorithm)selectedIndex;
                }
            }
           
            ApplyDitherOptions(null);
        }

        private void ColorPaletteCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Try to get the ComboBox from the sender
            var combo = sender as ComboBox;

            // If sender isn't the ComboBox (e.g., event wired manually), try to find it by name
            if (combo == null)
            {
                combo = this.Controls.Find("ColorPaletteCombo", true).FirstOrDefault() as ComboBox;
            }

            // Get selected index (fallback to -1)
            int selectedIndex = combo?.SelectedIndex ?? -1;

            ActivePalette = selectedIndex == 0 ? SixColorPalette : SevenColorPalette;

            ApplyDitherOptions(null);
        }
    }
 }
