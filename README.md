<p align="center">
  <img src="assets/logo.svg" width="128" height="128" alt="PDFOCRExtractor logo">
</p>

# PDFOCRExtractor

A Windows Forms desktop utility that scans a folder of PDF files, extracts text (using the PDF text layer when available and OCR via iText7, DocNet/PDFium and Tesseract otherwise), and exports the results to an Excel workbook with ClosedXML.

## Screenshot

PDFOCRExtractor main window

## Features

- Browse a PDF folder (or drag and drop a folder onto the window), optionally search subfolders, and filter files by pattern (default `*.pdf`).
- Remove individual files from the processing list before extraction.
- Extract drawing/document metadata using a custom file prefix (for example `SYS`, `RFI`, `DOC`, `MEMO`).
- Uses native PDF text extraction first and falls back to Tesseract OCR for scanned pages.
- OCR language picker (`eng`, `ara`, `eng+ara`, `fra`, `deu`, `spa`, `ita`, `rus`, `tur`). Combine languages with `+`, for example `eng+ara`.
- Optional page limit per PDF (`Max pages`, 0 = all pages).
- Export extracted and structured data to Excel, with an optional CSV + JSON copy of the same data written next to the workbook.
- Settings (folder, prefix, filter, OCR language, page limit, export options) are remembered between runs in `%APPDATA%\PDFOCRExtractor\settings.json`.
- Every log line is also written to `%APPDATA%\PDFOCRExtractor\logs\app-yyyyMMdd.log`.
- The reference and subject patterns can be changed without rebuilding, by editing `settings.json`:
  - `UrRefPattern`: regex with one capture group for the document reference (default `ur\s+Ref\.?\s*[:=]?\s*([^\r\n]+)`).
  - `SubjectPattern`: regex matching the start of the subject line; the rest of that line is captured after it.
  - `SignaturePatterns`: list of regexes that mark the end of the subject text.
  - Restart the app after editing the file.

## Requirements

- Windows
- .NET 8 SDK (`net8.0-windows`)
- Tesseract language data (`eng.traineddata`, plus one `.traineddata` per extra OCR language you select)

The repository includes `tessdata/eng.traineddata`. At runtime the app looks for the traineddata files in this order:

1. `C:\tessdata`
2. `tessdata` beside the application executable
3. `%USERPROFILE%\Documents\PDFOCRExtractor\tessdata`

Additional languages can be downloaded from https://github.com/tesseract-ocr/tessdata and placed in the same folder (for example `ara.traineddata` for Arabic).

## Build

```powershell
dotnet restore
dotnet build -c Release
```

Publish a self-contained Windows executable:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true
```

## Usage

1. Run `PDFOCRExtractor.exe`.
2. Select the PDF folder to scan (or drag and drop the folder onto the window).
3. Choose the Excel output path.
4. Set the file prefix, filter, OCR language and page limit options.
5. Click **Extract to Excel**.

## Project layout

- `Form1.cs` - the main window: file discovery, extraction loop, Excel writing and UI wiring.
- `AppSettings.cs` - settings load/save (`settings.json`) and the default extraction patterns.
- `LogFile.cs` - file logging.
- `Exporters.cs` - CSV and JSON export alongside the workbook.
- `assets/logo.ico`, `assets/logo.svg` - application logo and exe icon.
- `.github/workflows/build.yml` - builds the project on every push and pull request.

## License

See LICENSE.
