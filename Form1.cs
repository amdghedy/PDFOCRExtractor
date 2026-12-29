using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using Tesseract;
using ClosedXML.Excel;
using Docnet.Core;
using Docnet.Core.Models;

namespace PDFOCRExtractor
{
    public partial class Form1 : Form
    {
        // Configuration
        private readonly string tesseractDataPath = @"C:\tessdata";
        private List<string> _pdfFiles = new List<string>();
        private CancellationTokenSource? _cancellationTokenSource;
        private bool _isProcessing = false;
        private string _rootFolderPath = "";
        private AppSettings _settings = new AppSettings();

        public Form1()
        {
            InitializeComponent();
            // Use the dynamic path
            tesseractDataPath = GetTesseractDataPath();
            _settings = AppSettings.Load();
            ApplySettings();
            WireDragAndDrop();
            FormClosing += Form1_FormClosing;
            SetupInitialUI();
        }

        private void ApplySettings()
        {
            if (!string.IsNullOrWhiteSpace(_settings.Prefix)) txtPrefix.Text = _settings.Prefix;
            if (!string.IsNullOrWhiteSpace(_settings.FileFilter)) txtFileFilter.Text = _settings.FileFilter;
            chkRecursive.Checked = _settings.SearchSubfolders;
            chkExportCsvJson.Checked = _settings.ExportCsvAndJson;
            numMaxPages.Value = Math.Max(0, Math.Min(_settings.MaxPagesPerPdf, (int)numMaxPages.Maximum));

            string lang = string.IsNullOrWhiteSpace(_settings.OcrLanguage) ? "eng" : _settings.OcrLanguage;
            if (!cmbOcrLanguage.Items.Contains(lang)) cmbOcrLanguage.Items.Add(lang);
            cmbOcrLanguage.SelectedItem = lang;
        }

        private void SaveSettings()
        {
            _settings.Prefix = txtPrefix.Text?.Trim() ?? "SYS";
            _settings.FileFilter = txtFileFilter.Text?.Trim() ?? "*.pdf";
            _settings.SearchSubfolders = chkRecursive.Checked;
            _settings.ExportCsvAndJson = chkExportCsvJson.Checked;
            _settings.OcrLanguage = GetOcrLanguage();
            _settings.RootFolder = _rootFolderPath;
            _settings.MaxPagesPerPdf = (int)numMaxPages.Value;
            _settings.Save();
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            SaveSettings();
        }

        private void WireDragAndDrop()
        {
            AllowDrop = true;
            DragEnter += Form1_DragEnter;
            DragDrop += Form1_DragDrop;
            lstPdfFiles.AllowDrop = true;
            lstPdfFiles.DragEnter += Form1_DragEnter;
            lstPdfFiles.DragDrop += Form1_DragDrop;
        }

        private void Form1_DragEnter(object? sender, DragEventArgs e)
        {
            if (e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
        }

        private void Form1_DragDrop(object? sender, DragEventArgs e)
        {
            if (_isProcessing) return;
            if (e.Data == null || !e.Data.GetDataPresent(DataFormats.FileDrop)) return;

            var paths = e.Data.GetData(DataFormats.FileDrop) as string[];
            string? folder = paths?.FirstOrDefault(Directory.Exists);
            if (folder == null) return;

            txtPdfPath.Text = folder;
            _rootFolderPath = folder;
            LogMessage($"Selected root folder (drag & drop): {folder}");
            LoadPdfFilesFromFolder(folder);
        }

        private string GetOcrLanguage()
        {
            string lang = cmbOcrLanguage.SelectedItem?.ToString() ?? cmbOcrLanguage.Text;
            return string.IsNullOrWhiteSpace(lang) ? "eng" : lang.Trim();
        }

        private IEnumerable<string> GetRequiredTrainedData()
        {
            return GetOcrLanguage()
                .Split('+', StringSplitOptions.RemoveEmptyEntries)
                .Select(l => l.Trim() + ".traineddata")
                .Where(f => f.Length > ".traineddata".Length);
        }

        private bool AreTrainedDataPresent(out List<string> missing)
        {
            missing = new List<string>();
            foreach (var file in GetRequiredTrainedData())
            {
                if (!File.Exists(Path.Combine(tesseractDataPath, file)))
                {
                    missing.Add(file);
                }
            }
            return missing.Count == 0;
        }

        private bool MatchesAnySignaturePattern(string line)
        {
            var patterns = _settings.SignaturePatterns;
            if (patterns == null || patterns.Length == 0) return false;

            foreach (var pattern in patterns)
            {
                if (string.IsNullOrWhiteSpace(pattern)) continue;
                try
                {
                    if (Regex.IsMatch(line, pattern, RegexOptions.IgnoreCase)) return true;
                }
                catch
                {
                    // Ignore a bad user-supplied pattern instead of crashing the extraction.
                }
            }
            return false;
        }

        private string GetSubjectStartPattern()
        {
            return string.IsNullOrWhiteSpace(_settings.SubjectPattern)
                ? @"^\s*Subject\s*[:=]?\s*"
                : _settings.SubjectPattern;
        }

        private void SetupInitialUI()
        {
            LogMessage("PDF OCR to Excel Extractor - Custom Prefix Search");
            LogMessage("========================================");
            LogMessage("Ready to extract data from PDF files with custom prefix filtering.");
            LogMessage("1. Browse and select a root folder containing PDF files");
            LogMessage("2. Enter your custom prefix/appreviation (e.g., SYS, RFI, DOC, MEMO)");
            LogMessage("3. The program will search all subfolders for matching files");
            LogMessage("4. Browse and select Excel output location");
            LogMessage("5. Click 'Extract to Excel' to start processing");
            LogMessage("");
            LogMessage("Note: For image-based PDFs, OCR will be used automatically.");
            LogMessage("Structured data extraction will look for 'ur Ref.:' and 'Subject:' patterns.");

            // Check if Tesseract data exists
            CheckTesseractData();
        }

        private void CheckTesseractData()
        {
            if (!Directory.Exists(tesseractDataPath))
            {
                LogMessage($"WARNING: Tesseract data folder not found at: {tesseractDataPath}");
                LogMessage("Please download the traineddata files you need from:");
                LogMessage("https://github.com/tesseract-ocr/tessdata");
                LogMessage("and place them in C:\\tessdata folder.");
                return;
            }

            if (!AreTrainedDataPresent(out var missing))
            {
                LogMessage($"WARNING: missing Tesseract data for language '{GetOcrLanguage()}': {string.Join(", ", missing)}");
                LogMessage("Download the files from: https://github.com/tesseract-ocr/tessdata");
            }
            else
            {
                LogMessage($"✓ Tesseract data found ({GetOcrLanguage()}). Ready for OCR processing.");
            }
        }

        private void BtnBrowsePdf_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Select root folder to search for PDF files";
                fbd.ShowNewFolderButton = true;

                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtPdfPath.Text = fbd.SelectedPath;
                    _rootFolderPath = fbd.SelectedPath;
                    LogMessage($"Selected root folder: {fbd.SelectedPath}");

                    // Load PDF files from the folder with filtering
                    LoadPdfFilesFromFolder(fbd.SelectedPath);
                }
            }
        }



        private string GetTesseractDataPath()
        {
            // For development environment
            string devPath = @"C:\tessdata";
            if (Directory.Exists(devPath) && File.Exists(Path.Combine(devPath, "eng.traineddata")))
            {
                return devPath;
            }

            // For published application
            string appPath = AppDomain.CurrentDomain.BaseDirectory;
            string embeddedPath = Path.Combine(appPath, "tessdata");

            if (Directory.Exists(embeddedPath) && File.Exists(Path.Combine(embeddedPath, "eng.traineddata")))
            {
                return embeddedPath;
            }

            // Fallback to user's documents
            string userPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "PDFOCRExtractor", "tessdata");
            Directory.CreateDirectory(userPath);
            return userPath;
        }


        private void LoadPdfFilesFromFolder(string rootFolderPath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(rootFolderPath) || !Directory.Exists(rootFolderPath))
                {
                    LogMessage("ERROR: Invalid root folder path.");
                    return;
                }

                _pdfFiles.Clear();
                lstPdfFiles.Items.Clear();
                lblStats.Text = "Files Found: 0";

                string prefix = txtPrefix.Text?.Trim() ?? "SYS";
                string fileFilter = txtFileFilter.Text?.Trim() ?? "*.pdf";
                bool searchSubfolders = chkRecursive.Checked;

                LogMessage($"");
                LogMessage($"Searching for files with prefix: '{prefix}'");
                LogMessage($"File filter pattern: {fileFilter}");
                LogMessage($"Search subfolders: {(searchSubfolders ? "Yes" : "No")}");
                LogMessage($"Starting search in: {rootFolderPath}");

                // Get files based on search criteria
                var searchOption = searchSubfolders ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;

                // Build search pattern
                string searchPattern = fileFilter;
                if (!fileFilter.Contains("*") && !fileFilter.Contains("?"))
                {
                    searchPattern = $"*{fileFilter}";
                }

                // Get all PDF files
                var allFiles = Directory.GetFiles(rootFolderPath, searchPattern, searchOption)
                    .OrderBy(f => f)
                    .ToList();

                LogMessage($"Found {allFiles.Count} total files matching pattern '{searchPattern}' in the search area.");

                // Apply prefix filter
                var prefixRegex = new Regex($"^{Regex.Escape(prefix)}", RegexOptions.IgnoreCase);
                var filteredFiles = allFiles
                    .Where(f => prefixRegex.IsMatch(Path.GetFileName(f)))
                    .ToList();

                foreach (var file in filteredFiles)
                {
                    _pdfFiles.Add(file);
                    string relativePath = GetRelativePath(file, rootFolderPath);
                    lstPdfFiles.Items.Add($"{Path.GetFileName(file)} [{relativePath}]");
                }

                LogMessage($"Found {_pdfFiles.Count} files matching prefix '{prefix}' and filter '{fileFilter}'");

                // Auto-generate Excel output path
                string outputFolder = rootFolderPath;
                string folderName = new DirectoryInfo(rootFolderPath).Name;
                string sanitizedPrefix = Regex.Replace(prefix, "[^a-zA-Z0-9]", "");
                string excelFileName = $"{sanitizedPrefix}_PDF_Extraction_{folderName}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                txtExcelPath.Text = Path.Combine(outputFolder, excelFileName);

                // Enable extract button if files are found
                btnExtract.Enabled = _pdfFiles.Count > 0;
                lblCurrentFile.Text = $"File: 0 of {_pdfFiles.Count}";
                lblStats.Text = $"Files Found: {_pdfFiles.Count}";

                if (_pdfFiles.Count == 0)
                {
                    string exampleFiles = string.Join(", ", allFiles.Take(5).Select(f => Path.GetFileName(f)));
                    LogMessage("WARNING: No files matching the prefix and filter were found.");
                    LogMessage($"Available files in folder: {exampleFiles}");
                    MessageBox.Show($"No files matching the prefix '{prefix}' and filter '{fileFilter}' were found in the selected folder and subfolders.\n\nTry different prefix or filter settings.", "No Files Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                LogMessage($"ERROR loading PDF files: {ex.Message}");
                MessageBox.Show($"Error loading PDF files:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetRelativePath(string fullPath, string rootPath)
        {
            if (string.IsNullOrWhiteSpace(fullPath) || string.IsNullOrWhiteSpace(rootPath))
                return "";

            try
            {
                Uri rootUri = new Uri(rootPath);
                if (!rootUri.AbsolutePath.EndsWith("/"))
                    rootUri = new Uri(rootUri.AbsoluteUri + "/");

                Uri fileUri = new Uri(fullPath);
                Uri relativeUri = rootUri.MakeRelativeUri(fileUri);

                string relativePath = Uri.UnescapeDataString(relativeUri.ToString());
                return string.IsNullOrWhiteSpace(relativePath) ? "." : Path.GetDirectoryName(relativePath) ?? ".";
            }
            catch
            {
                return Path.GetDirectoryName(fullPath)?.Replace(rootPath, "")?.Trim('\\') ?? ".";
            }
        }

        private void BtnBrowseExcel_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Files (*.xlsx)|*.xlsx|All Files (*.*)|*.*";
                sfd.Title = "Save Excel file as";
                sfd.DefaultExt = "xlsx";
                sfd.AddExtension = true;
                sfd.RestoreDirectory = true;

                // Set default filename based on folder name if available
                if (!string.IsNullOrEmpty(txtPdfPath.Text) && Directory.Exists(txtPdfPath.Text))
                {
                    string folderName = new DirectoryInfo(txtPdfPath.Text).Name;
                    string prefix = txtPrefix.Text?.Trim() ?? "SYS";
                    string sanitizedPrefix = Regex.Replace(prefix, "[^a-zA-Z0-9]", "");
                    sfd.InitialDirectory = txtPdfPath.Text;
                    sfd.FileName = $"{sanitizedPrefix}_PDF_Extraction_{folderName}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                }

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    txtExcelPath.Text = sfd.FileName;
                    LogMessage($"Output set to: {sfd.FileName}");

                    // Enable extract button if both paths are set
                    btnExtract.Enabled = _pdfFiles.Count > 0 && !string.IsNullOrEmpty(txtExcelPath.Text);
                }
            }
        }

        private void BtnRemoveFile_Click(object sender, EventArgs e)
        {
            if (lstPdfFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select one or more files to remove.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Get selected indices in reverse order to avoid index shifting
            var selectedIndices = lstPdfFiles.SelectedIndices.Cast<int>().OrderByDescending(i => i).ToList();

            foreach (int index in selectedIndices)
            {
                if (index >= 0 && index < _pdfFiles.Count)
                {
                    string removedFile = _pdfFiles[index];
                    _pdfFiles.RemoveAt(index);
                    lstPdfFiles.Items.RemoveAt(index);
                    LogMessage($"Removed file: {Path.GetFileName(removedFile)}");
                }
            }

            LogMessage($"Total files remaining: {_pdfFiles.Count}");
            lblCurrentFile.Text = $"File: 0 of {_pdfFiles.Count}";
            lblStats.Text = $"Files Found: {_pdfFiles.Count}";
            btnExtract.Enabled = _pdfFiles.Count > 0;
        }

        private void LstPdfFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstPdfFiles.SelectedItems.Count > 0)
            {
                int selectedIndex = lstPdfFiles.SelectedIndex;
                if (selectedIndex >= 0 && selectedIndex < _pdfFiles.Count)
                {
                    string selectedFile = _pdfFiles[selectedIndex];
                    LogMessage($"Selected file: {Path.GetFileName(selectedFile)}");
                    if (!string.IsNullOrEmpty(_rootFolderPath))
                    {
                        string relativePath = GetRelativePath(selectedFile, _rootFolderPath);
                        LogMessage($"Full path: {selectedFile}");
                        LogMessage($"Relative path: {relativePath}");
                    }
                }
            }
        }

        private async void BtnExtract_Click(object sender, EventArgs e)
        {
            if (_isProcessing)
            {
                // Cancel processing
                if (_cancellationTokenSource != null)
                {
                    _cancellationTokenSource.Cancel();
                    btnExtract.Text = "Cancelling...";
                    btnExtract.Enabled = false;
                    return;
                }
                return;
            }

            // Validation
            if (_pdfFiles.Count == 0)
            {
                MessageBox.Show("Please select at least one PDF file.", "No Files", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string excelPath = txtExcelPath.Text?.Trim();
            if (string.IsNullOrEmpty(excelPath))
            {
                MessageBox.Show("Please specify output Excel file path.", "No Output", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Check if Tesseract data exists for every selected OCR language
            bool dataFolderExists = Directory.Exists(tesseractDataPath);
            var missingData = new List<string>();
            bool dataPresent = dataFolderExists && AreTrainedDataPresent(out missingData);

            if (!dataPresent)
            {
                string missingList = dataFolderExists && missingData.Count > 0
                    ? string.Join(", ", missingData)
                    : "traineddata files";

                var result = MessageBox.Show(
                    $"Tesseract OCR data is missing ({missingList}). Would you like to download it now?\n\n" +
                    "Download from: https://github.com/tesseract-ocr/tessdata\n" +
                    "Place the .traineddata files in C:\\tessdata folder.",
                    "Tesseract Data Missing",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = "https://github.com/tesseract-ocr/tessdata",
                        UseShellExecute = true
                    });
                }
                return;
            }

            // Confirm overwrite if file exists
            if (File.Exists(excelPath))
            {
                var result = MessageBox.Show(
                    $"The file '{Path.GetFileName(excelPath)}' already exists. Do you want to overwrite it?",
                    "File Exists",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.No)
                {
                    return;
                }
            }

            // Disable controls during processing
            _isProcessing = true;
            btnExtract.Text = "Cancel Processing";
            btnBrowsePdf.Enabled = false;
            btnBrowseExcel.Enabled = false;
            btnRemoveFile.Enabled = false;
            txtPrefix.Enabled = false;
            txtFileFilter.Enabled = false;
            chkRecursive.Enabled = false;
            txtLog.Clear();
            progressBar.Value = 0;
            lblCurrentFile.Text = "Starting processing...";

            LogMessage("========================================");
            LogMessage("Starting PDF extraction process...");
            LogMessage($"Total PDF files to process: {_pdfFiles.Count}");
            LogMessage($"Output Excel: {excelPath}");
            LogMessage($"File prefix used: '{txtPrefix.Text?.Trim() ?? "SYS"}'");
            LogMessage($"File filter used: '{txtFileFilter.Text?.Trim() ?? "*.pdf"}'");
            LogMessage($"Search subfolders: {(chkRecursive.Checked ? "Yes" : "No")}");
            LogMessage("========================================");

            _cancellationTokenSource = new CancellationTokenSource();

            try
            {
                await Task.Run(() => ExtractMultiplePdfToExcel(excelPath, _cancellationTokenSource.Token), _cancellationTokenSource.Token);

                if (!_cancellationTokenSource.Token.IsCancellationRequested)
                {
                    LogMessage("========================================");
                    LogMessage("Extraction completed successfully!");
                    LogMessage($"Output saved to: {excelPath}");
                    LogMessage("========================================");

                    MessageBox.Show(
                        $"Extraction completed successfully!\n\nOutput saved to:\n{excelPath}\n\nTotal files processed: {_pdfFiles.Count}",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Open the Excel file
                    if (File.Exists(excelPath))
                    {
                        var openResult = MessageBox.Show(
                            "Would you like to open the Excel file now?",
                            "Open Output",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (openResult == DialogResult.Yes)
                        {
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                            {
                                FileName = excelPath,
                                UseShellExecute = true
                            });
                        }
                    }
                }
                else
                {
                    LogMessage("========================================");
                    LogMessage("Processing was cancelled by user.");
                    LogMessage("========================================");
                    MessageBox.Show("Processing was cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (OperationCanceledException)
            {
                LogMessage("========================================");
                LogMessage("Processing was cancelled.");
                LogMessage("========================================");
            }
            catch (Exception ex)
            {
                LogMessage($"ERROR: {ex.Message}");
                if (ex.InnerException != null)
                {
                    LogMessage($"INNER ERROR: {ex.InnerException.Message}");
                }
                LogMessage($"Stack Trace: {ex.StackTrace}");

                MessageBox.Show(
                    $"Error during extraction:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // Re-enable controls
                _isProcessing = false;
                btnExtract.Text = "Extract to Excel";
                btnExtract.Enabled = true;
                btnBrowsePdf.Enabled = true;
                btnBrowseExcel.Enabled = true;
                btnRemoveFile.Enabled = true;
                txtPrefix.Enabled = true;
                txtFileFilter.Enabled = true;
                chkRecursive.Enabled = true;

                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
            }
        }

        private void ExtractMultiplePdfToExcel(string excelPath, CancellationToken cancellationToken)
        {
            LogMessage($"Starting extraction of {_pdfFiles.Count} PDF files...");

            // Create main workbook
            using (XLWorkbook workbook = new XLWorkbook())
            {
                // Create summary sheet
                var summarySheet = workbook.Worksheets.Add("Processing Summary");
                summarySheet.Cell(1, 1).Value = "PDF Processing Summary";
                summarySheet.Cell(1, 1).Style.Font.Bold = true;
                summarySheet.Cell(1, 1).Style.Font.FontSize = 14;
                summarySheet.Cell(2, 1).Value = $"Start Time: {DateTime.Now}";
                summarySheet.Cell(3, 1).Value = $"Root Folder: {_rootFolderPath}";
                summarySheet.Cell(4, 1).Value = $"File Prefix: {txtPrefix.Text?.Trim() ?? "SYS"}";
                summarySheet.Cell(5, 1).Value = $"File Filter: {txtFileFilter.Text?.Trim() ?? "*.pdf"}";
                summarySheet.Cell(6, 1).Value = $"Search Subfolders: {(chkRecursive.Checked ? "Yes" : "No")}";
                summarySheet.Cell(7, 1).Value = $"Total Files: {_pdfFiles.Count}";
                summarySheet.Cell(8, 1).Value = "Files Processed:";
                summarySheet.Row(1).Height = 30;

                // Create main data sheets
                var allExtractedDataSheet = workbook.Worksheets.Add("All Extracted Data");
                var allStructuredDataSheet = workbook.Worksheets.Add("All Structured Data");

                // Set up headers for extracted data sheet
                allExtractedDataSheet.Cell(1, 1).Value = "Source File";
                allExtractedDataSheet.Cell(1, 2).Value = "Relative Path";
                allExtractedDataSheet.Cell(1, 3).Value = "Page Number";
                allExtractedDataSheet.Cell(1, 4).Value = "Extracted Text";
                allExtractedDataSheet.Cell(1, 5).Value = "Confidence";
                allExtractedDataSheet.Cell(1, 6).Value = "Source";

                // Set up headers for structured data sheet
                allStructuredDataSheet.Cell(1, 1).Value = "Source File";
                allStructuredDataSheet.Cell(1, 2).Value = "Relative Path";
                allStructuredDataSheet.Cell(1, 3).Value = "Document Name";
                allStructuredDataSheet.Cell(1, 4).Value = "Subject";
                allStructuredDataSheet.Cell(1, 5).Value = "Signature Reached";
                allStructuredDataSheet.Cell(1, 6).Value = "Lines Extracted";
                allStructuredDataSheet.Cell(1, 7).Value = "Source Page";
                allStructuredDataSheet.Cell(1, 8).Value = "Confidence";

                // Format headers
                FormatHeaders(allExtractedDataSheet, 1, 6);
                FormatHeaders(allStructuredDataSheet, 1, 8);

                int extractedDataRow = 2;
                int structuredDataRow = 2;
                int processedCount = 0;
                int successfulCount = 0;
                int errorCount = 0;

                var processingResults = new List<FileProcessingResult>();
                var exportPageRows = new List<ExportPageRow>();
                var exportStructuredRows = new List<ExportStructuredRow>();

                // Process each PDF file
                for (int fileIndex = 0; fileIndex < _pdfFiles.Count; fileIndex++)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        break;
                    }

                    string pdfFile = _pdfFiles[fileIndex];
                    string fileName = Path.GetFileName(pdfFile);
                    string relativePath = !string.IsNullOrEmpty(_rootFolderPath) ? GetRelativePath(pdfFile, _rootFolderPath) : Path.GetDirectoryName(pdfFile) ?? ".";

                    cancellationToken.ThrowIfCancellationRequested();

                    UpdateCurrentFileStatus(fileIndex + 1, _pdfFiles.Count);
                    LogMessage($"");
                    LogMessage($"[File {fileIndex + 1}/{_pdfFiles.Count}] Processing: {fileName}");
                    if (!string.IsNullOrEmpty(relativePath) && relativePath != ".")
                    {
                        LogMessage($"  Relative path: {relativePath}");
                    }

                    var fileResult = new FileProcessingResult
                    {
                        FileName = fileName,
                        FilePath = pdfFile,
                        RelativePath = relativePath,
                        StartTime = DateTime.Now
                    };

                    try
                    {
                        var extractedData = ExtractSinglePdfData(pdfFile, cancellationToken);
                        fileResult.IsSuccess = true;
                        fileResult.EndTime = DateTime.Now;
                        fileResult.ProcessingTime = fileResult.EndTime - fileResult.StartTime;

                        // Add extracted data to main sheet
                        foreach (var pageData in extractedData.PageData)
                        {
                            allExtractedDataSheet.Cell(extractedDataRow, 1).Value = fileName;
                            allExtractedDataSheet.Cell(extractedDataRow, 2).Value = relativePath;
                            allExtractedDataSheet.Cell(extractedDataRow, 3).Value = pageData.PageNumber;
                            allExtractedDataSheet.Cell(extractedDataRow, 4).Value = pageData.ExtractedText;
                            allExtractedDataSheet.Cell(extractedDataRow, 5).Value = pageData.Confidence;
                            allExtractedDataSheet.Cell(extractedDataRow, 6).Value = pageData.Source;

                            allExtractedDataSheet.Cell(extractedDataRow, 4).Style.Alignment.WrapText = true;
                            allExtractedDataSheet.Cell(extractedDataRow, 5).Style.NumberFormat.Format = "0.00%";

                            exportPageRows.Add(new ExportPageRow
                            {
                                FileName = fileName,
                                RelativePath = relativePath,
                                PageNumber = pageData.PageNumber,
                                ExtractedText = pageData.ExtractedText,
                                Confidence = pageData.Confidence,
                                Source = pageData.Source
                            });

                            extractedDataRow++;
                        }

                        // Add structured data to main sheet (only first occurrence per file)
                        if (extractedData.StructuredData != null)
                        {
                            var structuredData = extractedData.StructuredData;
                            allStructuredDataSheet.Cell(structuredDataRow, 1).Value = fileName;
                            allStructuredDataSheet.Cell(structuredDataRow, 2).Value = relativePath;
                            allStructuredDataSheet.Cell(structuredDataRow, 3).Value = structuredData.DocumentName;
                            allStructuredDataSheet.Cell(structuredDataRow, 4).Value = structuredData.SubjectText;
                            allStructuredDataSheet.Cell(structuredDataRow, 5).Value = structuredData.ReachedSignature ? "Yes" : "No";
                            allStructuredDataSheet.Cell(structuredDataRow, 6).Value = structuredData.SubjectLineCount;
                            allStructuredDataSheet.Cell(structuredDataRow, 7).Value = structuredData.SourcePage;
                            allStructuredDataSheet.Cell(structuredDataRow, 8).Value = structuredData.Confidence;

                            allStructuredDataSheet.Cell(structuredDataRow, 4).Style.Alignment.WrapText = true;
                            allStructuredDataSheet.Cell(structuredDataRow, 8).Style.NumberFormat.Format = "0.00%";

                            exportStructuredRows.Add(new ExportStructuredRow
                            {
                                FileName = fileName,
                                RelativePath = relativePath,
                                DocumentName = structuredData.DocumentName,
                                Subject = structuredData.SubjectText,
                                SignatureReached = structuredData.ReachedSignature,
                                LinesExtracted = structuredData.SubjectLineCount,
                                SourcePage = structuredData.SourcePage,
                                Confidence = structuredData.Confidence
                            });

                            structuredDataRow++;
                        }

                        successfulCount++;
                        LogMessage($"✓ Successfully processed: {fileName}");
                    }
                    catch (OperationCanceledException)
                    {
                        throw;
                    }
                    catch (Exception ex)
                    {
                        fileResult.IsSuccess = false;
                        fileResult.ErrorMessage = ex.Message;
                        fileResult.EndTime = DateTime.Now;
                        fileResult.ProcessingTime = fileResult.EndTime - fileResult.StartTime;

                        errorCount++;
                        LogMessage($"✗ Error processing {fileName}: {ex.Message}");
                        if (ex.StackTrace != null)
                        {
                            LogMessage($"  Stack Trace: {ex.StackTrace.Substring(0, Math.Min(ex.StackTrace.Length, 200))}...");
                        }
                    }

                    processingResults.Add(fileResult);
                    processedCount++;

                    // Update progress
                    int progressPercentage = (int)((fileIndex + 1) * 100.0 / _pdfFiles.Count);
                    UpdateProgress(progressPercentage);

                    // Small delay to keep UI responsive
                    Thread.Sleep(50);
                }

                // Update summary sheet
                summarySheet.Cell(8, 2).Value = $"{processedCount}/{_pdfFiles.Count} files processed";
                summarySheet.Cell(9, 1).Value = "Successful:";
                summarySheet.Cell(9, 2).Value = $"{successfulCount} files";
                summarySheet.Cell(10, 1).Value = "Errors:";
                summarySheet.Cell(10, 2).Value = $"{errorCount} files";
                summarySheet.Cell(11, 1).Value = $"End Time: {DateTime.Now}";

                // Add detailed results to summary sheet
                summarySheet.Cell(13, 1).Value = "Detailed Results:";
                summarySheet.Cell(13, 1).Style.Font.Bold = true;

                summarySheet.Cell(14, 1).Value = "File Name";
                summarySheet.Cell(14, 2).Value = "Relative Path";
                summarySheet.Cell(14, 3).Value = "Status";
                summarySheet.Cell(14, 4).Value = "Processing Time";
                summarySheet.Cell(14, 5).Value = "Error Message";

                FormatHeaders(summarySheet, 14, 5);

                for (int i = 0; i < processingResults.Count; i++)
                {
                    var result = processingResults[i];
                    int row = 15 + i;

                    summarySheet.Cell(row, 1).Value = result.FileName;
                    summarySheet.Cell(row, 2).Value = result.RelativePath;
                    summarySheet.Cell(row, 3).Value = result.IsSuccess ? "✓ Success" : "✗ Error";
                    summarySheet.Cell(row, 4).Value = $"{result.ProcessingTime.TotalSeconds:F1} seconds";

                    if (!result.IsSuccess && !string.IsNullOrEmpty(result.ErrorMessage))
                    {
                        summarySheet.Cell(row, 5).Value = result.ErrorMessage.Length > 50
                            ? result.ErrorMessage.Substring(0, 50) + "..."
                            : result.ErrorMessage;
                    }
                }

                // Auto-fit columns for all sheets
                allExtractedDataSheet.Columns().AdjustToContents();
                allStructuredDataSheet.Columns().AdjustToContents();
                summarySheet.Columns().AdjustToContents();

                // Save workbook
                LogMessage("Saving Excel file...");
                try
                {
                    workbook.SaveAs(excelPath);
                    LogMessage($"✓ Excel file saved successfully to: {excelPath}");
                }
                catch (Exception ex)
                {
                    LogMessage($"ERROR saving Excel file: {ex.Message}");
                    throw;
                }

                // Optional CSV / JSON copies next to the Excel file
                if (chkExportCsvJson.Checked)
                {
                    try
                    {
                        string pagesCsv = Exporters.PagesCsvPath(excelPath);
                        string structuredCsv = Exporters.StructuredCsvPath(excelPath);
                        string jsonPath = Exporters.JsonPath(excelPath);

                        Exporters.ExportCsv(pagesCsv, structuredCsv, exportPageRows, exportStructuredRows);
                        Exporters.ExportJson(jsonPath, exportPageRows, exportStructuredRows);

                        LogMessage($"✓ CSV saved: {pagesCsv}");
                        LogMessage($"✓ CSV saved: {structuredCsv}");
                        LogMessage($"✓ JSON saved: {jsonPath}");
                    }
                    catch (Exception ex)
                    {
                        LogMessage($"ERROR saving CSV/JSON: {ex.Message}");
                    }
                }
            }

            UpdateProgress(100);
            UpdateCurrentFileStatus(_pdfFiles.Count, _pdfFiles.Count);
        }

        private PdfExtractionResult ExtractSinglePdfData(string pdfFilePath, CancellationToken cancellationToken)
        {
            var result = new PdfExtractionResult
            {
                PageData = new List<PageExtractionData>()
            };

            if (string.IsNullOrWhiteSpace(pdfFilePath) || !File.Exists(pdfFilePath))
            {
                throw new FileNotFoundException("PDF file not found", pdfFilePath);
            }

            int totalPages = 0;
            string pdfFileName = Path.GetFileNameWithoutExtension(pdfFilePath);

            // Get total page count
            try
            {
                using (var docReader = DocLib.Instance.GetDocReader(pdfFilePath, new PageDimensions(1080, 1920)))
                {
                    totalPages = docReader?.GetPageCount() ?? 0;
                    LogMessage($"  Total pages: {totalPages}");
                }
            }
            catch (Exception ex)
            {
                LogMessage($"  Error getting page count: {ex.Message}");
                throw;
            }

            if (totalPages == 0)
            {
                throw new Exception("PDF contains no pages");
            }

            if (_settings.MaxPagesPerPdf > 0 && totalPages > _settings.MaxPagesPerPdf)
            {
                LogMessage($"  Limiting extraction to the first {_settings.MaxPagesPerPdf} of {totalPages} pages.");
                totalPages = _settings.MaxPagesPerPdf;
            }

            // Process each page
            for (int pageNum = 1; pageNum <= totalPages; pageNum++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                LogMessage($"  [Page {pageNum}/{totalPages}] Processing...");

                try
                {
                    string extractedText = "";
                    string source = "";
                    float confidence = 0.0f;

                    // Try text extraction first
                    try
                    {
                        using (PdfReader reader = new PdfReader(pdfFilePath))
                        using (iText.Kernel.Pdf.PdfDocument pdfDoc = new iText.Kernel.Pdf.PdfDocument(reader))
                        {
                            if (pageNum <= pdfDoc.GetNumberOfPages())
                            {
                                var page = pdfDoc.GetPage(pageNum);
                                ITextExtractionStrategy strategy = new SimpleTextExtractionStrategy();
                                extractedText = PdfTextExtractor.GetTextFromPage(page, strategy)?.Trim() ?? "";

                                if (!string.IsNullOrWhiteSpace(extractedText) && extractedText.Length > 10)
                                {
                                    source = "Text Layer";
                                    confidence = 100.0f;
                                    LogMessage($"    → Text extracted: {extractedText.Length} characters");

                                    // For first page, extract structured data if not already done
                                    if (pageNum == 1 && result.StructuredData == null)
                                    {
                                        result.StructuredData = ExtractStructuredData(extractedText, pdfFileName, pageNum);
                                        if (result.StructuredData != null)
                                        {
                                            LogMessage($"    → Structured data extracted from text layer");
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        LogMessage($"    → Text extraction error: {ex.Message}");
                    }

                    // If no text found or very little text, use OCR
                    if (string.IsNullOrWhiteSpace(extractedText) || extractedText.Length < 10)
                    {
                        LogMessage($"    → Using OCR for this page...");
                        var ocrResult = ExtractTextWithOCR(pdfFilePath, pageNum);
                        extractedText = ocrResult.Text;
                        confidence = ocrResult.Confidence;
                        source = $"OCR ({confidence:P0} confidence)";

                        // For first page, extract structured data if not already done
                        if (pageNum == 1 && result.StructuredData == null && !string.IsNullOrWhiteSpace(extractedText))
                        {
                            result.StructuredData = ExtractStructuredData(extractedText, pdfFileName, pageNum);
                            if (result.StructuredData != null)
                            {
                                LogMessage($"    → Structured data extracted with {(result.StructuredData.ReachedSignature ? "signature termination" : "manual termination")}");
                                LogMessage($"    → Subject contains {result.StructuredData.SubjectLineCount} lines");
                            }
                        }
                    }

                    // Add page data
                    if (!string.IsNullOrWhiteSpace(extractedText))
                    {
                        result.PageData.Add(new PageExtractionData
                        {
                            PageNumber = pageNum,
                            ExtractedText = extractedText.Trim(),
                            Confidence = confidence,
                            Source = source
                        });
                    }
                    else
                    {
                        LogMessage($"    → No text extracted from this page");
                        result.PageData.Add(new PageExtractionData
                        {
                            PageNumber = pageNum,
                            ExtractedText = "[No text extracted]",
                            Confidence = 0.0f,
                            Source = "No text found"
                        });
                    }
                }
                catch (Exception ex)
                {
                    LogMessage($"    → Error on page {pageNum}: {ex.Message}");
                    result.PageData.Add(new PageExtractionData
                    {
                        PageNumber = pageNum,
                        ExtractedText = $"[Error: {ex.Message}]",
                        Confidence = 0.0f,
                        Source = "Error"
                    });
                }
            }

            // If no structured data was extracted, create empty one
            if (result.StructuredData == null)
            {
                result.StructuredData = new StructuredDocumentData
                {
                    DocumentName = pdfFileName,
                    SubjectText = "",
                    SourcePage = 1,
                    Confidence = 0.0f
                };
                LogMessage($"  → No structured data patterns found. Using filename as document name.");
            }

            return result;
        }

        private (string Text, float Confidence) ExtractTextWithOCR(string pdfPath, int pageNum)
        {
            string extractedText = "";
            float confidence = 0.0f;

            try
            {
                // Check if Tesseract language data exists
                string ocrLanguage = GetOcrLanguage();
                foreach (var trainedFile in GetRequiredTrainedData())
                {
                    string trainedPath = Path.Combine(tesseractDataPath, trainedFile);
                    if (!File.Exists(trainedPath))
                    {
                        LogMessage($"    → Tesseract data file not found: {trainedPath}");
                        return ("[OCR Error: Tesseract data file not found]", 0.0f);
                    }
                }

                using (var docReader = DocLib.Instance.GetDocReader(pdfPath, new PageDimensions(1080, 1920)))
                using (var engine = new TesseractEngine(tesseractDataPath, ocrLanguage, EngineMode.Default))
                {
                    var pageReader = docReader?.GetPageReader(pageNum - 1);
                    if (pageReader == null)
                    {
                        return ("[OCR Error: Page reader not available]", 0.0f);
                    }

                    var rawBytes = pageReader.GetImage();
                    int width = pageReader.GetPageWidth();
                    int height = pageReader.GetPageHeight();

                    // Convert raw bytes to Bitmap
                    using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
                    {
                        var bitmapData = bitmap.LockBits(
                            new Rectangle(0, 0, width, height),
                            ImageLockMode.WriteOnly,
                            bitmap.PixelFormat);

                        if (rawBytes.Length > 0)
                        {
                            System.Runtime.InteropServices.Marshal.Copy(rawBytes, 0, bitmapData.Scan0, rawBytes.Length);
                        }
                        bitmap.UnlockBits(bitmapData);

                        // Convert to byte array for Tesseract
                        using (var memStream = new MemoryStream())
                        {
                            bitmap.Save(memStream, System.Drawing.Imaging.ImageFormat.Png);
                            memStream.Position = 0;

                            // Process with Tesseract
                            using (var pix = Pix.LoadFromMemory(memStream.ToArray()))
                            using (var page = engine.Process(pix))
                            {
                                extractedText = page?.GetText() ?? "";
                                confidence = page?.GetMeanConfidence() ?? 0.0f;

                                LogMessage($"    → OCR completed: {extractedText.Length} characters (confidence: {confidence:P0})");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessage($"    → OCR Error: {ex.Message}");
                extractedText = $"[OCR Error: {ex.Message}]";
                confidence = 0.0f;
            }

            return (extractedText.Trim(), confidence / 100.0f);
        }

        private StructuredDocumentData? ExtractStructuredData(string text, string pdfFileName, int pageNum)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(text))
                {
                    return null;
                }

                string documentName = "";
                string subjectText = "";
                bool foundUrRef = false;
                bool foundSubject = false;
                bool reachedSignature = false;

                LogMessage($"    → Analyzing text for structured data patterns...");

                // Split text into lines for processing
                var lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.None);

                // Method 1: Look for "ur Ref.:" pattern (configurable through settings.json)
                string urRefPattern = string.IsNullOrWhiteSpace(_settings.UrRefPattern)
                    ? @"ur\s+Ref\.?\s*[:=]?\s*([^\r\n]+)"
                    : _settings.UrRefPattern;

                Match urRefMatch;
                try
                {
                    urRefMatch = Regex.Match(text, urRefPattern, RegexOptions.IgnoreCase | RegexOptions.Multiline);
                }
                catch
                {
                    urRefMatch = Regex.Match(text, @"ur\s+Ref\.?\s*[:=]?\s*([^\r\n]+)", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                }
                if (urRefMatch.Success && urRefMatch.Groups.Count > 1)
                {
                    documentName = urRefMatch.Groups[1].Value.Trim();
                    foundUrRef = true;
                    LogMessage($"    → Found 'ur Ref.' pattern: {documentName}");
                }

                // Method 2: If not found, look for variations
                if (!foundUrRef)
                {
                    var alternativeMatch = Regex.Match(text, @"(?:our|your|ur|ref|reference)\s+(?:ref|reference)?\.?\s*[:=]?\s*([^\r\n]+)", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                    if (alternativeMatch.Success && alternativeMatch.Groups.Count > 1)
                    {
                        documentName = alternativeMatch.Groups[1].Value.Trim();
                        foundUrRef = true;
                        LogMessage($"    → Found alternative reference pattern: {documentName}");
                    }
                }

                // Method 3: If still not found, use filename as fallback
                if (!foundUrRef)
                {
                    documentName = pdfFileName;
                    LogMessage($"    → Using filename as document name: {documentName}");
                }

                // Extract Subject text - look for "Subject:" pattern
                int subjectStartIndex = -1;
                for (int i = 0; i < lines.Length; i++)
                {
                    if (Regex.IsMatch(lines[i], GetSubjectStartPattern(), RegexOptions.IgnoreCase))
                    {
                        subjectStartIndex = i;
                        foundSubject = true;
                        LogMessage($"    → Found 'Subject:' at line {i + 1}");
                        break;
                    }
                }

                if (foundSubject && subjectStartIndex >= 0)
                {
                    var subjectLines = new List<string>();
                    bool capturingSubject = true;
                    bool foundSignature = false;

                    // Get the rest of the subject line after "Subject:"
                    var subjectLine = lines[subjectStartIndex];
                    var subjectMatch = Regex.Match(subjectLine, GetSubjectStartPattern() + "(.*)", RegexOptions.IgnoreCase);
                    if (subjectMatch.Success && subjectMatch.Groups.Count > 1)
                    {
                        var firstPart = subjectMatch.Groups[1].Value.Trim();
                        if (!string.IsNullOrWhiteSpace(firstPart))
                        {
                            subjectLines.Add(firstPart);
                        }
                    }

                    // Continue adding lines until we hit "Yours faithfully," or other signature patterns
                    for (int i = subjectStartIndex + 1; i < lines.Length && capturingSubject; i++)
                    {
                        string currentLine = lines[i].Trim();

                        // Check for signature patterns - these mark the end of the subject content
                        if (MatchesAnySignaturePattern(currentLine))
                        {
                            LogMessage($"    → Found signature pattern: '{currentLine}'");
                            foundSignature = true;
                            reachedSignature = true;
                            capturingSubject = false;
                            break;
                        }

                        // Also check for common closing patterns that might appear before signatures
                        if (Regex.IsMatch(currentLine, @"^\s*Thank\s+you[,\.]?\s*$", RegexOptions.IgnoreCase) ||
                            Regex.IsMatch(currentLine, @"^\s*Thanks[,\.]?\s*$", RegexOptions.IgnoreCase))
                        {
                            // Look ahead to see if this is followed by a signature
                            for (int j = 1; j <= 3; j++)
                            {
                                if (i + j < lines.Length)
                                {
                                    string nextLine = lines[i + j].Trim();
                                    if (MatchesAnySignaturePattern(nextLine))
                                    {
                                        LogMessage($"    → Found precursor to signature: '{currentLine}'");
                                        reachedSignature = true;
                                        capturingSubject = false;
                                        break;
                                    }
                                }
                            }

                            if (!capturingSubject) break;
                        }

                        // Skip empty lines but continue capturing
                        if (string.IsNullOrWhiteSpace(currentLine))
                        {
                            // Only add empty lines if we've already started capturing content
                            if (subjectLines.Count > 0)
                            {
                                subjectLines.Add(currentLine);
                            }
                            continue;
                        }

                        // Stop if we hit another header-like pattern (only if we haven't found substantial content yet)
                        if (subjectLines.Count < 5 && Regex.IsMatch(currentLine, @"^\s*(?:Date|To|From|CC|BCC|Attachments|Re|Fwd)\s*[:=]?\s*", RegexOptions.IgnoreCase))
                        {
                            LogMessage($"    → Found another header pattern: '{currentLine}'");
                            capturingSubject = false;
                            break;
                        }

                        // Add the line to subject content
                        subjectLines.Add(currentLine);
                    }

                    subjectText = string.Join("\n", subjectLines).Trim();

                    if (foundSignature)
                    {
                        LogMessage($"    → Extracted Subject text until signature: {subjectText.Substring(0, Math.Min(subjectText.Length, 100))}...");
                    }
                    else if (!string.IsNullOrWhiteSpace(subjectText))
                    {
                        LogMessage($"    → Extracted Subject text (no signature found): {subjectText.Substring(0, Math.Min(subjectText.Length, 100))}...");
                    }
                    else
                    {
                        LogMessage($"    → No subject content found after 'Subject:' line");
                    }
                }
                else
                {
                    LogMessage($"    → No 'Subject:' pattern found");

                    // Fallback: Try to find content between common patterns
                    var fallbackContent = ExtractFallbackContent(text);
                    if (!string.IsNullOrWhiteSpace(fallbackContent))
                    {
                        subjectText = fallbackContent;
                        LogMessage($"    → Used fallback content extraction: {subjectText.Substring(0, Math.Min(subjectText.Length, 50))}...");
                    }
                }

                // Create structured data object
                var result = new StructuredDocumentData
                {
                    DocumentName = documentName,
                    SubjectText = subjectText,
                    SourcePage = pageNum,
                    Confidence = reachedSignature ? 95.0f : 85.0f // Higher confidence if we found signature
                };

                return result;

            }
            catch (Exception ex)
            {
                LogMessage($"    → Error extracting structured data: {ex.Message}");
                return null;
            }
        }

        private string ExtractFallbackContent(string text)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(text))
                    return "";

                var lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.None);
                var contentLines = new List<string>();
                bool inContent = false;
                bool foundEnd = false;

                // Look for common content start and end markers
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i].Trim();

                    // Start capturing after common headers
                    if (!inContent && (line.StartsWith("Dear", StringComparison.OrdinalIgnoreCase) ||
                                      line.StartsWith("Hello", StringComparison.OrdinalIgnoreCase) ||
                                      Regex.IsMatch(line, @"^\s*To\s*[:=]?\s*", RegexOptions.IgnoreCase)))
                    {
                        inContent = true;
                        continue;
                    }

                    if (inContent)
                    {
                        // Check for signature/end patterns
                        if (MatchesAnySignaturePattern(line))
                        {
                            foundEnd = true;
                            break;
                        }

                        // Also check for common closing patterns
                        if (i > 0 && Regex.IsMatch(lines[i - 1].Trim(), @"^\s*Thank\s+you[,\.]?\s*$", RegexOptions.IgnoreCase) &&
                            MatchesAnySignaturePattern(line))
                        {
                            foundEnd = true;
                            break;
                        }

                        // Skip empty lines at the beginning
                        if (string.IsNullOrWhiteSpace(line) && contentLines.Count == 0)
                            continue;

                        contentLines.Add(line);
                    }
                }

                // If no end was found, limit to first 20 lines
                if (!foundEnd && contentLines.Count > 20)
                {
                    contentLines = contentLines.Take(20).ToList();
                }

                return string.Join("\n", contentLines).Trim();
            }
            catch
            {
                return "";
            }
        }

        private void FormatHeaders(IXLWorksheet sheet, int row, int columnCount)
        {
            if (sheet == null) return;

            for (int col = 1; col <= columnCount; col++)
            {
                var cell = sheet.Cell(row, col);
                if (cell != null)
                {
                    cell.Style.Font.Bold = true;
                    cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                }
            }
            sheet.Row(row).Height = 25;
        }

        private void LogMessage(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return;

            LogFile.Write(message);

            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(new Action(() =>
                {
                    if (txtLog != null && !txtLog.IsDisposed)
                    {
                        txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
                        txtLog.ScrollToCaret();
                    }
                }));
            }
            else
            {
                if (txtLog != null && !txtLog.IsDisposed)
                {
                    txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
                    txtLog.ScrollToCaret();
                }
            }
        }

        private void UpdateProgress(int value)
        {
            int safeValue = Math.Min(Math.Max(value, 0), 100);

            if (progressBar.InvokeRequired)
            {
                progressBar.Invoke(new Action(() =>
                {
                    if (progressBar != null && !progressBar.IsDisposed)
                    {
                        progressBar.Value = safeValue;
                    }
                }));
            }
            else
            {
                if (progressBar != null && !progressBar.IsDisposed)
                {
                    progressBar.Value = safeValue;
                }
            }
        }

        private void UpdateCurrentFileStatus(int currentFile, int totalFiles)
        {
            string statusText = $"File: {currentFile} of {totalFiles}";

            if (lblCurrentFile.InvokeRequired)
            {
                lblCurrentFile.Invoke(new Action(() =>
                {
                    if (lblCurrentFile != null && !lblCurrentFile.IsDisposed)
                    {
                        lblCurrentFile.Text = statusText;
                    }
                }));
            }
            else
            {
                if (lblCurrentFile != null && !lblCurrentFile.IsDisposed)
                {
                    lblCurrentFile.Text = statusText;
                }
            }
        }
    }

    // Supporting classes
    public class FileProcessingResult
    {
        public string FileName { get; set; } = "";
        public string FilePath { get; set; } = "";
        public string RelativePath { get; set; } = "";
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; } = "";
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public TimeSpan ProcessingTime { get; set; }
    }

    public class PdfExtractionResult
    {
        public List<PageExtractionData> PageData { get; set; } = new List<PageExtractionData>();
        public StructuredDocumentData? StructuredData { get; set; }
    }

    public class PageExtractionData
    {
        public int PageNumber { get; set; }
        public string ExtractedText { get; set; } = "";
        public float Confidence { get; set; }
        public string Source { get; set; } = "";
    }

    public class StructuredDocumentData
    {
        public string DocumentName { get; set; } = "";
        public string SubjectText { get; set; } = "";
        public int SourcePage { get; set; } = 1;
        public float Confidence { get; set; } = 0.0f;
        public bool ReachedSignature { get; set; } = false;
        public string SignaturePatternFound { get; set; } = "";
        public int SubjectLineCount { get; set; } = 0;
    }
}
