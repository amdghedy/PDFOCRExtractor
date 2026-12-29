# PDFOCRExtractor

A Windows Forms desktop utility that scans a folder of PDF files, extracts text (using the PDF text layer when available and OCR via iText7, DocNet/PDFium and Tesseract otherwise), and exports the results to an Excel workbook with ClosedXML.

## Screenshot

![PDFOCRExtractor main window](screenshots/pdf-ocr-extractor.png)

## Features

- Browse a PDF folder, optionally search subfolders, and filter files by pattern (default `*.pdf`).
- Remove individual files from the processing list before extraction.
- Extract drawing/document metadata using a custom file prefix (for example `SYS`, `RFI`, `DOC`, `MEMO`).
- Uses native PDF text extraction first and falls back to Tesseract OCR for scanned pages.
- Export extracted and structured data to Excel.

## Requirements

- Windows
- .NET 8 SDK (`net8.0-windows`)
- Tesseract language data (`eng.traineddata`)

The repository includes `tessdata/eng.traineddata`. At runtime the app looks for `eng.traineddata` in this order:

1. `C:\tessdata`
2. `tessdata` beside the application executable
3. `%USERPROFILE%\Documents\PDFOCRExtractor\tessdata`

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
2. Select the PDF folder to scan.
3. Choose the Excel output path.
4. Set the file prefix and filter options.
5. Click **Extract to Excel**.

## License

See [LICENSE](LICENSE).
