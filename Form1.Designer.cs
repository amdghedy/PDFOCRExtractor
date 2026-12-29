namespace PDFOCRExtractor
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblPdf = new System.Windows.Forms.Label();
            this.txtPdfPath = new System.Windows.Forms.TextBox();
            this.btnBrowsePdf = new System.Windows.Forms.Button();
            this.lblExcel = new System.Windows.Forms.Label();
            this.txtExcelPath = new System.Windows.Forms.TextBox();
            this.btnBrowseExcel = new System.Windows.Forms.Button();
            this.btnExtract = new System.Windows.Forms.Button();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblLog = new System.Windows.Forms.Label();
            this.txtLog = new System.Windows.Forms.RichTextBox();
            this.lstPdfFiles = new System.Windows.Forms.ListBox();
            this.btnRemoveFile = new System.Windows.Forms.Button();
            this.lblFiles = new System.Windows.Forms.Label();
            this.lblCurrentFile = new System.Windows.Forms.Label();
            this.lblFilter = new System.Windows.Forms.Label();
            this.txtFileFilter = new System.Windows.Forms.TextBox();
            this.chkRecursive = new System.Windows.Forms.CheckBox();
            this.lblStats = new System.Windows.Forms.Label();
            this.lblPrefix = new System.Windows.Forms.Label();
            this.txtPrefix = new System.Windows.Forms.TextBox();
            this.lblExample = new System.Windows.Forms.Label();
            this.lblOcrLang = new System.Windows.Forms.Label();
            this.cmbOcrLanguage = new System.Windows.Forms.ComboBox();
            this.chkExportCsvJson = new System.Windows.Forms.CheckBox();
            this.lblMaxPages = new System.Windows.Forms.Label();
            this.numMaxPages = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxPages)).BeginInit();
            this.SuspendLayout();
            // 
            // lblPdf
            // 
            this.lblPdf.AutoSize = true;
            this.lblPdf.Location = new System.Drawing.Point(20, 20);
            this.lblPdf.Name = "lblPdf";
            this.lblPdf.Size = new System.Drawing.Size(67, 15);
            this.lblPdf.TabIndex = 0;
            this.lblPdf.Text = "PDF Folder:";
            // 
            // txtPdfPath
            // 
            this.txtPdfPath.Location = new System.Drawing.Point(100, 17);
            this.txtPdfPath.Name = "txtPdfPath";
            this.txtPdfPath.ReadOnly = true;
            this.txtPdfPath.Size = new System.Drawing.Size(300, 23);
            this.txtPdfPath.TabIndex = 1;
            // 
            // btnBrowsePdf
            // 
            this.btnBrowsePdf.Location = new System.Drawing.Point(410, 16);
            this.btnBrowsePdf.Name = "btnBrowsePdf";
            this.btnBrowsePdf.Size = new System.Drawing.Size(80, 25);
            this.btnBrowsePdf.TabIndex = 2;
            this.btnBrowsePdf.Text = "Browse Folder";
            this.btnBrowsePdf.UseVisualStyleBackColor = true;
            this.btnBrowsePdf.Click += new System.EventHandler(this.BtnBrowsePdf_Click);
            // 
            // lblExcel
            // 
            this.lblExcel.AutoSize = true;
            this.lblExcel.Location = new System.Drawing.Point(20, 60);
            this.lblExcel.Name = "lblExcel";
            this.lblExcel.Size = new System.Drawing.Size(71, 15);
            this.lblExcel.TabIndex = 3;
            this.lblExcel.Text = "Excel Output:";
            // 
            // txtExcelPath
            // 
            this.txtExcelPath.Location = new System.Drawing.Point(100, 57);
            this.txtExcelPath.Name = "txtExcelPath";
            this.txtExcelPath.ReadOnly = true;
            this.txtExcelPath.Size = new System.Drawing.Size(300, 23);
            this.txtExcelPath.TabIndex = 4;
            // 
            // btnBrowseExcel
            // 
            this.btnBrowseExcel.Location = new System.Drawing.Point(410, 56);
            this.btnBrowseExcel.Name = "btnBrowseExcel";
            this.btnBrowseExcel.Size = new System.Drawing.Size(80, 25);
            this.btnBrowseExcel.TabIndex = 5;
            this.btnBrowseExcel.Text = "Browse Excel";
            this.btnBrowseExcel.UseVisualStyleBackColor = true;
            this.btnBrowseExcel.Click += new System.EventHandler(this.BtnBrowseExcel_Click);
            // 
            // btnExtract
            // 
            this.btnExtract.Enabled = false;
            this.btnExtract.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnExtract.Location = new System.Drawing.Point(100, 136);
            this.btnExtract.Name = "btnExtract";
            this.btnExtract.Size = new System.Drawing.Size(150, 35);
            this.btnExtract.TabIndex = 6;
            this.btnExtract.Text = "Extract to Excel";
            this.btnExtract.UseVisualStyleBackColor = true;
            this.btnExtract.Click += new System.EventHandler(this.BtnExtract_Click);
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(100, 186);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(490, 25);
            this.progressBar.TabIndex = 7;
            // 
            // lblLog
            // 
            this.lblLog.AutoSize = true;
            this.lblLog.Location = new System.Drawing.Point(20, 360);
            this.lblLog.Name = "lblLog";
            this.lblLog.Size = new System.Drawing.Size(28, 15);
            this.lblLog.TabIndex = 8;
            this.lblLog.Text = "Log:";
            // 
            // txtLog
            // 
            this.txtLog.Location = new System.Drawing.Point(100, 356);
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.Size = new System.Drawing.Size(490, 180);
            this.txtLog.TabIndex = 9;
            this.txtLog.Text = "";
            // 
            // lstPdfFiles
            // 
            this.lstPdfFiles.FormattingEnabled = true;
            this.lstPdfFiles.ItemHeight = 15;
            this.lstPdfFiles.Location = new System.Drawing.Point(100, 266);
            this.lstPdfFiles.Name = "lstPdfFiles";
            this.lstPdfFiles.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.lstPdfFiles.Size = new System.Drawing.Size(400, 84);
            this.lstPdfFiles.TabIndex = 10;
            this.lstPdfFiles.SelectedIndexChanged += new System.EventHandler(this.LstPdfFiles_SelectedIndexChanged);
            // 
            // btnRemoveFile
            // 
            this.btnRemoveFile.Location = new System.Drawing.Point(510, 290);
            this.btnRemoveFile.Name = "btnRemoveFile";
            this.btnRemoveFile.Size = new System.Drawing.Size(80, 30);
            this.btnRemoveFile.TabIndex = 11;
            this.btnRemoveFile.Text = "Remove";
            this.btnRemoveFile.UseVisualStyleBackColor = true;
            this.btnRemoveFile.Click += new System.EventHandler(this.BtnRemoveFile_Click);
            // 
            // lblFiles
            // 
            this.lblFiles.AutoSize = true;
            this.lblFiles.Location = new System.Drawing.Point(20, 266);
            this.lblFiles.Name = "lblFiles";
            this.lblFiles.Size = new System.Drawing.Size(65, 15);
            this.lblFiles.TabIndex = 12;
            this.lblFiles.Text = "PDF Files:";
            // 
            // lblCurrentFile
            // 
            this.lblCurrentFile.AutoSize = true;
            this.lblCurrentFile.Location = new System.Drawing.Point(250, 136);
            this.lblCurrentFile.Name = "lblCurrentFile";
            this.lblCurrentFile.Size = new System.Drawing.Size(72, 15);
            this.lblCurrentFile.TabIndex = 13;
            this.lblCurrentFile.Text = "File: 0 of 0";
            // 
            // lblFilter
            // 
            this.lblFilter.AutoSize = true;
            this.lblFilter.Location = new System.Drawing.Point(20, 152);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(63, 15);
            this.lblFilter.TabIndex = 14;
            this.lblFilter.Text = "File Filter:";
            // 
            // txtFileFilter
            // 
            this.txtFileFilter.Location = new System.Drawing.Point(490, 149);
            this.txtFileFilter.Name = "txtFileFilter";
            this.txtFileFilter.Size = new System.Drawing.Size(100, 23);
            this.txtFileFilter.TabIndex = 15;
            this.txtFileFilter.Text = "*.pdf";
            this.txtFileFilter.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // chkRecursive
            // 
            this.chkRecursive.AutoSize = true;
            this.chkRecursive.Checked = true;
            this.chkRecursive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkRecursive.Location = new System.Drawing.Point(350, 151);
            this.chkRecursive.Name = "chkRecursive";
            this.chkRecursive.Size = new System.Drawing.Size(120, 19);
            this.chkRecursive.TabIndex = 14;
            this.chkRecursive.Text = "Search Subfolders";
            this.chkRecursive.UseVisualStyleBackColor = true;
            // 
            // lblStats
            // 
            this.lblStats.AutoSize = true;
            this.lblStats.Location = new System.Drawing.Point(20, 226);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new System.Drawing.Size(70, 15);
            this.lblStats.TabIndex = 16;
            this.lblStats.Text = "Files Found: 0";
            // 
            // lblPrefix
            // 
            this.lblPrefix.AutoSize = true;
            this.lblPrefix.Location = new System.Drawing.Point(20, 102);
            this.lblPrefix.Name = "lblPrefix";
            this.lblPrefix.Size = new System.Drawing.Size(92, 15);
            this.lblPrefix.TabIndex = 17;
            this.lblPrefix.Text = "File Prefix/Abrv:";
            // 
            // txtPrefix
            // 
            this.txtPrefix.Location = new System.Drawing.Point(120, 99);
            this.txtPrefix.Name = "txtPrefix";
            this.txtPrefix.Size = new System.Drawing.Size(120, 23);
            this.txtPrefix.TabIndex = 12;
            this.txtPrefix.Text = "SYS";
            this.txtPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblExample
            // 
            this.lblExample.AutoSize = true;
            this.lblExample.Location = new System.Drawing.Point(250, 102);
            this.lblExample.Name = "lblExample";
            this.lblExample.Size = new System.Drawing.Size(227, 15);
            this.lblExample.TabIndex = 18;
            this.lblExample.Text = "Examples: SYS, RFI, DOC, MEMO, REPORT";
            // 
            // lblOcrLang
            // 
            this.lblOcrLang.AutoSize = true;
            this.lblOcrLang.Location = new System.Drawing.Point(135, 226);
            this.lblOcrLang.Name = "lblOcrLang";
            this.lblOcrLang.Size = new System.Drawing.Size(84, 15);
            this.lblOcrLang.TabIndex = 19;
            this.lblOcrLang.Text = "OCR Language:";
            // 
            // cmbOcrLanguage
            // 
            this.cmbOcrLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOcrLanguage.FormattingEnabled = true;
            this.cmbOcrLanguage.Items.AddRange(new object[] {
            "eng",
            "ara",
            "eng+ara",
            "fra",
            "deu",
            "spa",
            "ita",
            "rus",
            "tur"});
            this.cmbOcrLanguage.Location = new System.Drawing.Point(225, 222);
            this.cmbOcrLanguage.Name = "cmbOcrLanguage";
            this.cmbOcrLanguage.Size = new System.Drawing.Size(85, 23);
            this.cmbOcrLanguage.TabIndex = 20;
            // 
            // chkExportCsvJson
            // 
            this.chkExportCsvJson.AutoSize = true;
            this.chkExportCsvJson.Location = new System.Drawing.Point(325, 224);
            this.chkExportCsvJson.Name = "chkExportCsvJson";
            this.chkExportCsvJson.Size = new System.Drawing.Size(165, 19);
            this.chkExportCsvJson.TabIndex = 21;
            this.chkExportCsvJson.Text = "Also export CSV + JSON";
            this.chkExportCsvJson.UseVisualStyleBackColor = true;
            // 
            // lblMaxPages
            // 
            this.lblMaxPages.AutoSize = true;
            this.lblMaxPages.Location = new System.Drawing.Point(500, 102);
            this.lblMaxPages.Name = "lblMaxPages";
            this.lblMaxPages.Size = new System.Drawing.Size(63, 15);
            this.lblMaxPages.TabIndex = 22;
            this.lblMaxPages.Text = "Max pages:";
            // 
            // numMaxPages
            // 
            this.numMaxPages.Location = new System.Drawing.Point(570, 99);
            this.numMaxPages.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numMaxPages.Name = "numMaxPages";
            this.numMaxPages.Size = new System.Drawing.Size(55, 23);
            this.numMaxPages.TabIndex = 23;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 551);
            this.Controls.Add(this.numMaxPages);
            this.Controls.Add(this.lblMaxPages);
            this.Controls.Add(this.chkExportCsvJson);
            this.Controls.Add(this.cmbOcrLanguage);
            this.Controls.Add(this.lblOcrLang);
            this.Controls.Add(this.lblExample);
            this.Controls.Add(this.txtPrefix);
            this.Controls.Add(this.lblPrefix);
            this.Controls.Add(this.lblStats);
            this.Controls.Add(this.chkRecursive);
            this.Controls.Add(this.txtFileFilter);
            this.Controls.Add(this.lblFilter);
            this.Controls.Add(this.lblCurrentFile);
            this.Controls.Add(this.lblFiles);
            this.Controls.Add(this.btnRemoveFile);
            this.Controls.Add(this.lstPdfFiles);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.lblLog);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.btnExtract);
            this.Controls.Add(this.btnBrowseExcel);
            this.Controls.Add(this.txtExcelPath);
            this.Controls.Add(this.lblExcel);
            this.Controls.Add(this.btnBrowsePdf);
            this.Controls.Add(this.txtPdfPath);
            this.Controls.Add(this.lblPdf);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PDF OCR to Excel Extractor - Custom Prefix Search";
            ((System.ComponentModel.ISupportInitialize)(this.numMaxPages)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPdf;
        private System.Windows.Forms.TextBox txtPdfPath;
        private System.Windows.Forms.Button btnBrowsePdf;
        private System.Windows.Forms.Label lblExcel;
        private System.Windows.Forms.TextBox txtExcelPath;
        private System.Windows.Forms.Button btnBrowseExcel;
        private System.Windows.Forms.Button btnExtract;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblLog;
        private System.Windows.Forms.RichTextBox txtLog;
        private System.Windows.Forms.ListBox lstPdfFiles;
        private System.Windows.Forms.Button btnRemoveFile;
        private System.Windows.Forms.Label lblFiles;
        private System.Windows.Forms.Label lblCurrentFile;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.TextBox txtFileFilter;
        private System.Windows.Forms.CheckBox chkRecursive;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.Label lblPrefix;
        private System.Windows.Forms.TextBox txtPrefix;
        private System.Windows.Forms.Label lblExample;
        private System.Windows.Forms.Label lblOcrLang;
        private System.Windows.Forms.ComboBox cmbOcrLanguage;
        private System.Windows.Forms.CheckBox chkExportCsvJson;
        private System.Windows.Forms.Label lblMaxPages;
        private System.Windows.Forms.NumericUpDown numMaxPages;
    }
}
