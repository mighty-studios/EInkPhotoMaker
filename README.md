# EInk Photo Maker

A small **Windows 11** desktop application for preparing image files for use on **Waveshare 7.3" 6-color and 7-color E-Ink displays** (for example, the Spectra/ACeP style color e-paper panels commonly used in photo frame projects).

The app takes ordinary photos and converts them into display-ready bitmaps: correctly sized, oriented, color-adjusted, and dithered down to the limited palette the panel can actually show.

You'll then need to copy those converted images to the SDCard used with your Waveshare E-Ink display. 

![screenshot](screenshot.png)

## Features

- **Non-destructive workflow** - source images are read-only and are never modified or overwritten. Converted files are written only to a separate output folder.
- **Batch-friendly** - point it at a folder of images and step through them one at a time. Saving an image automatically advances to the next one.
- **Automatic orientation detection** - landscape vs. portrait is detected from each image and the matching mode is selected automatically.
- **Crop** to the panel's aspect ratio (800x480 landscape or 480x800 portrait).
- **Color adjustments** - brightness, contrast, saturation, and greyscale.
- **Palette selection** - choose a 6-color or 7-color target palette.
- **Dithering** - Atkinson, Floyd-Steinberg, or Stucki algorithms to map the image onto the panel palette.
- **Output** - 24-bpp `.bmp` files at the exact panel resolution.

## Install

Download the latest [Release](https://github.com/mighty-bean/EInkPhotoMaker/releases) zip file, unzip the contents to a folder on your Windows 11 PC and launch **EInkPhotoMaker.exe.**

Need help with Zip files? [Visit Here](https://support.microsoft.com/en-us/windows/zip-and-unzip-files-8d28fa72-f2f9-712f-67df-f80cf89fd4e5)

## Usage

The intended use is to quickly process all images in a **source** folder, writing the converted files to an **output** folder. The goal is to be able to iterate easily through many files in a session making small adjustments to each image as needed.

1. **Select Source Folder** - choose a folder containing the images you want to convert. Supported formats: `.jpg`, `.jpeg`, `.png`, `.bmp`, `.gif`, `.tif`, `.tiff`.
2. **Select Output Folder** - choose where converted images are written. This **must be different** from the source folder; source images are never altered.

3. **Step 1 - Crop Image** - orientation is auto-detected; adjust the crop region as needed.
4. **Step 2 - Adjust Colors** - tweak brightness, contrast, saturation, or convert to greyscale.
5. **Step 3 - Dither / Palette** - pick the 6- or 7-color palette and a dithering method (defaults to the 6-color palette).
6. **Save & Continue** - writes a 24-bpp BMP to the output folder using the source file's name. If a file with that name already exists, you'll be asked to confirm before it is overwritten. After saving, the app advances to the next image.

- The **Skip** button can be used to move to the next file in the source folder without saving.
- The **Back** button allows you to revist images already seen to process again.

## Notes

- Do not change the contents of the **source** folder while using the app.
- Output files are named after the source image (e.g. `photo.jpg` -> `photo.bmp`).
- The two predefined palettes in `Form1.cs` (`SixColorPalette` / `SevenColorPalette`) can be edited to match the exact colors of your specific panel. The default palettes are specifically for the Waveshare 7.3" 6- and 7-color E-Ink photo displays.

## Building from source

To build the project yourself from source code, you'll need Visual Studio 2022 (or later) and the .NET Framework 4.8

Open `EInkPhotoMaker.sln` in Visual Studio 2022 and build, or from a Developer command prompt:

```
msbuild EInkPhotoMaker.csproj /t:Build
```

The executable is produced in `bin\Debug\` (or `bin\Release\`).


---  
  

>If you enjoy this tool, please consider:

<a href="https://www.buymeacoffee.com/mighty_studios" target="_blank">
  <img src="https://cdn.buymeacoffee.com/buttons/default-yellow.png" alt="Buy Me A Coffee" height="41" width="174">
</a>

<small>(The joy I get from a free latte is incredible)</small> 
