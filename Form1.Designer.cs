namespace EInkPhotoMaker
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.SourceFolderLabel = new System.Windows.Forms.Label();
            this.SelectSource = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.StepTabs = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.LandscapeMode = new System.Windows.Forms.RadioButton();
            this.PortraitMode = new System.Windows.Forms.RadioButton();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.ResetColors = new System.Windows.Forms.Button();
            this.SaturationOn = new System.Windows.Forms.CheckBox();
            this.SaturationValue = new System.Windows.Forms.NumericUpDown();
            this.ContrastOn = new System.Windows.Forms.CheckBox();
            this.ContrastValue = new System.Windows.Forms.NumericUpDown();
            this.BrightnessOn = new System.Windows.Forms.CheckBox();
            this.BrightnessValue = new System.Windows.Forms.NumericUpDown();
            this.GreyscaleButton = new System.Windows.Forms.CheckBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.ColorPaletteCombo = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.DitheringMethod = new System.Windows.Forms.ComboBox();
            this.CurrentImageLabel = new System.Windows.Forms.Label();
            this.BackButton = new System.Windows.Forms.Button();
            this.NextButton = new System.Windows.Forms.Button();
            this.SaveImage = new System.Windows.Forms.Button();
            this.SelectOutput = new System.Windows.Forms.Button();
            this.OutputFolderLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.StepTabs.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SaturationValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ContrastValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BrightnessValue)).BeginInit();
            this.tabPage3.SuspendLayout();
            this.SuspendLayout();
            // 
            // SourceFolderLabel
            // 
            this.SourceFolderLabel.Location = new System.Drawing.Point(141, 16);
            this.SourceFolderLabel.Name = "SourceFolderLabel";
            this.SourceFolderLabel.Size = new System.Drawing.Size(370, 18);
            this.SourceFolderLabel.TabIndex = 0;
            this.SourceFolderLabel.Text = "Source Folder (unset)";
            // 
            // SelectSource
            // 
            this.SelectSource.Location = new System.Drawing.Point(9, 11);
            this.SelectSource.Name = "SelectSource";
            this.SelectSource.Size = new System.Drawing.Size(126, 23);
            this.SelectSource.TabIndex = 1;
            this.SelectSource.Text = "Select Source Folder";
            this.SelectSource.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(12, 226);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(800, 800);
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // StepTabs
            // 
            this.StepTabs.Controls.Add(this.tabPage1);
            this.StepTabs.Controls.Add(this.tabPage2);
            this.StepTabs.Controls.Add(this.tabPage3);
            this.StepTabs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StepTabs.Location = new System.Drawing.Point(12, 98);
            this.StepTabs.Name = "StepTabs";
            this.StepTabs.SelectedIndex = 0;
            this.StepTabs.Size = new System.Drawing.Size(800, 122);
            this.StepTabs.TabIndex = 7;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.LandscapeMode);
            this.tabPage1.Controls.Add(this.PortraitMode);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(792, 93);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "1: Crop Image";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // LandscapeMode
            // 
            this.LandscapeMode.AutoSize = true;
            this.LandscapeMode.Checked = true;
            this.LandscapeMode.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LandscapeMode.Location = new System.Drawing.Point(19, 16);
            this.LandscapeMode.Name = "LandscapeMode";
            this.LandscapeMode.Size = new System.Drawing.Size(150, 24);
            this.LandscapeMode.TabIndex = 1;
            this.LandscapeMode.TabStop = true;
            this.LandscapeMode.Text = "Landscape Mode";
            this.LandscapeMode.UseVisualStyleBackColor = true;
            // 
            // PortraitMode
            // 
            this.PortraitMode.AutoSize = true;
            this.PortraitMode.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PortraitMode.Location = new System.Drawing.Point(19, 46);
            this.PortraitMode.Name = "PortraitMode";
            this.PortraitMode.Size = new System.Drawing.Size(122, 24);
            this.PortraitMode.TabIndex = 0;
            this.PortraitMode.Text = "Portrait Mode";
            this.PortraitMode.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.ResetColors);
            this.tabPage2.Controls.Add(this.SaturationOn);
            this.tabPage2.Controls.Add(this.SaturationValue);
            this.tabPage2.Controls.Add(this.ContrastOn);
            this.tabPage2.Controls.Add(this.ContrastValue);
            this.tabPage2.Controls.Add(this.BrightnessOn);
            this.tabPage2.Controls.Add(this.BrightnessValue);
            this.tabPage2.Controls.Add(this.GreyscaleButton);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(792, 93);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "2: Adjust Colors";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // ResetColors
            // 
            this.ResetColors.Location = new System.Drawing.Point(711, 61);
            this.ResetColors.Name = "ResetColors";
            this.ResetColors.Size = new System.Drawing.Size(75, 23);
            this.ResetColors.TabIndex = 16;
            this.ResetColors.Text = "Reset";
            this.ResetColors.UseVisualStyleBackColor = true;
            // 
            // SaturationOn
            // 
            this.SaturationOn.AutoSize = true;
            this.SaturationOn.Location = new System.Drawing.Point(157, 64);
            this.SaturationOn.Name = "SaturationOn";
            this.SaturationOn.Size = new System.Drawing.Size(96, 20);
            this.SaturationOn.TabIndex = 15;
            this.SaturationOn.Text = "Saturation";
            this.SaturationOn.UseVisualStyleBackColor = true;
            // 
            // SaturationValue
            // 
            this.SaturationValue.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.SaturationValue.Location = new System.Drawing.Point(262, 63);
            this.SaturationValue.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.SaturationValue.Name = "SaturationValue";
            this.SaturationValue.Size = new System.Drawing.Size(73, 22);
            this.SaturationValue.TabIndex = 14;
            this.SaturationValue.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left;
            // 
            // ContrastOn
            // 
            this.ContrastOn.AutoSize = true;
            this.ContrastOn.Location = new System.Drawing.Point(157, 36);
            this.ContrastOn.Name = "ContrastOn";
            this.ContrastOn.Size = new System.Drawing.Size(83, 20);
            this.ContrastOn.TabIndex = 13;
            this.ContrastOn.Text = "Contrast";
            this.ContrastOn.UseVisualStyleBackColor = true;
            // 
            // ContrastValue
            // 
            this.ContrastValue.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.ContrastValue.Location = new System.Drawing.Point(262, 35);
            this.ContrastValue.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.ContrastValue.Name = "ContrastValue";
            this.ContrastValue.Size = new System.Drawing.Size(73, 22);
            this.ContrastValue.TabIndex = 12;
            this.ContrastValue.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left;
            // 
            // BrightnessOn
            // 
            this.BrightnessOn.AutoSize = true;
            this.BrightnessOn.Location = new System.Drawing.Point(157, 8);
            this.BrightnessOn.Name = "BrightnessOn";
            this.BrightnessOn.Size = new System.Drawing.Size(99, 20);
            this.BrightnessOn.TabIndex = 11;
            this.BrightnessOn.Text = "Brightness";
            this.BrightnessOn.UseVisualStyleBackColor = true;
            // 
            // BrightnessValue
            // 
            this.BrightnessValue.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.BrightnessValue.Location = new System.Drawing.Point(262, 7);
            this.BrightnessValue.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.BrightnessValue.Name = "BrightnessValue";
            this.BrightnessValue.Size = new System.Drawing.Size(73, 22);
            this.BrightnessValue.TabIndex = 10;
            this.BrightnessValue.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left;
            // 
            // GreyscaleButton
            // 
            this.GreyscaleButton.AutoSize = true;
            this.GreyscaleButton.Location = new System.Drawing.Point(25, 35);
            this.GreyscaleButton.Name = "GreyscaleButton";
            this.GreyscaleButton.Size = new System.Drawing.Size(97, 20);
            this.GreyscaleButton.TabIndex = 0;
            this.GreyscaleButton.Text = "Greyscale";
            this.GreyscaleButton.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.ColorPaletteCombo);
            this.tabPage3.Controls.Add(this.label1);
            this.tabPage3.Controls.Add(this.label4);
            this.tabPage3.Controls.Add(this.DitheringMethod);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(792, 93);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "3: Dither";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // ColorPaletteCombo
            // 
            this.ColorPaletteCombo.FormattingEnabled = true;
            this.ColorPaletteCombo.Items.AddRange(new object[] {
            "6 Color",
            "7 Color"});
            this.ColorPaletteCombo.Location = new System.Drawing.Point(618, 33);
            this.ColorPaletteCombo.Name = "ColorPaletteCombo";
            this.ColorPaletteCombo.Size = new System.Drawing.Size(126, 24);
            this.ColorPaletteCombo.TabIndex = 3;
            this.ColorPaletteCombo.SelectedIndexChanged += new System.EventHandler(this.ColorPaletteCombo_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(556, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Palette";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(33, 36);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(124, 16);
            this.label4.TabIndex = 1;
            this.label4.Text = "Dithering Method";
            // 
            // DitheringMethod
            // 
            this.DitheringMethod.FormattingEnabled = true;
            this.DitheringMethod.Items.AddRange(new object[] {
            "None"});
            this.DitheringMethod.Location = new System.Drawing.Point(163, 33);
            this.DitheringMethod.Name = "DitheringMethod";
            this.DitheringMethod.Size = new System.Drawing.Size(345, 24);
            this.DitheringMethod.TabIndex = 0;
            this.DitheringMethod.SelectedIndexChanged += new System.EventHandler(this.DitheringMethod_SelectedIndexChanged);
            // 
            // CurrentImageLabel
            // 
            this.CurrentImageLabel.BackColor = System.Drawing.SystemColors.ControlLight;
            this.CurrentImageLabel.Location = new System.Drawing.Point(78, 67);
            this.CurrentImageLabel.Name = "CurrentImageLabel";
            this.CurrentImageLabel.Size = new System.Drawing.Size(544, 25);
            this.CurrentImageLabel.TabIndex = 8;
            this.CurrentImageLabel.Text = "Current Image: ";
            this.CurrentImageLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // BackButton
            // 
            this.BackButton.Location = new System.Drawing.Point(12, 67);
            this.BackButton.Name = "BackButton";
            this.BackButton.Size = new System.Drawing.Size(60, 25);
            this.BackButton.TabIndex = 2;
            this.BackButton.Text = "< Back";
            this.BackButton.UseVisualStyleBackColor = true;
            // 
            // NextButton
            // 
            this.NextButton.Location = new System.Drawing.Point(628, 67);
            this.NextButton.Name = "NextButton";
            this.NextButton.Size = new System.Drawing.Size(60, 25);
            this.NextButton.TabIndex = 9;
            this.NextButton.Text = "Skip >";
            this.NextButton.UseVisualStyleBackColor = true;
            // 
            // SaveImage
            // 
            this.SaveImage.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.SaveImage.Location = new System.Drawing.Point(694, 63);
            this.SaveImage.Name = "SaveImage";
            this.SaveImage.Size = new System.Drawing.Size(114, 32);
            this.SaveImage.TabIndex = 0;
            this.SaveImage.Text = "Save && Continue >>";
            this.SaveImage.UseVisualStyleBackColor = true;
            // 
            // SelectOutput
            // 
            this.SelectOutput.Location = new System.Drawing.Point(9, 38);
            this.SelectOutput.Name = "SelectOutput";
            this.SelectOutput.Size = new System.Drawing.Size(126, 23);
            this.SelectOutput.TabIndex = 11;
            this.SelectOutput.Text = "Select Output Folder";
            this.SelectOutput.UseVisualStyleBackColor = true;
            // 
            // OutputFolderLabel
            // 
            this.OutputFolderLabel.Location = new System.Drawing.Point(141, 43);
            this.OutputFolderLabel.Name = "OutputFolderLabel";
            this.OutputFolderLabel.Size = new System.Drawing.Size(370, 18);
            this.OutputFolderLabel.TabIndex = 10;
            this.OutputFolderLabel.Text = "Output Folder (unset)";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(816, 1032);
            this.Controls.Add(this.SelectOutput);
            this.Controls.Add(this.OutputFolderLabel);
            this.Controls.Add(this.SaveImage);
            this.Controls.Add(this.NextButton);
            this.Controls.Add(this.BackButton);
            this.Controls.Add(this.CurrentImageLabel);
            this.Controls.Add(this.StepTabs);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.SelectSource);
            this.Controls.Add(this.SourceFolderLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Form1";
            this.Text = "EInk Photo Maker";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.StepTabs.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SaturationValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ContrastValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BrightnessValue)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label SourceFolderLabel;
        private System.Windows.Forms.Button SelectSource;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TabControl StepTabs;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.RadioButton LandscapeMode;
        private System.Windows.Forms.RadioButton PortraitMode;
        private System.Windows.Forms.Label CurrentImageLabel;
        private System.Windows.Forms.Button BackButton;
        private System.Windows.Forms.Button NextButton;
        private System.Windows.Forms.CheckBox BrightnessOn;
        private System.Windows.Forms.NumericUpDown BrightnessValue;
        private System.Windows.Forms.CheckBox GreyscaleButton;
        private System.Windows.Forms.CheckBox SaturationOn;
        private System.Windows.Forms.NumericUpDown SaturationValue;
        private System.Windows.Forms.CheckBox ContrastOn;
        private System.Windows.Forms.NumericUpDown ContrastValue;
        private System.Windows.Forms.Button ResetColors;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox DitheringMethod;
        private System.Windows.Forms.Button SaveImage;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox ColorPaletteCombo;
        private System.Windows.Forms.Button SelectOutput;
        private System.Windows.Forms.Label OutputFolderLabel;
    }
}

