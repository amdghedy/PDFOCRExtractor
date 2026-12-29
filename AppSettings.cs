using System;
using System.IO;
using System.Text.Json;

namespace PDFOCRExtractor
{
    /// <summary>
    /// User settings persisted to %APPDATA%\PDFOCRExtractor\settings.json
    /// so folder, prefix, filter, OCR language and extraction patterns survive restarts.
    /// </summary>
    public class AppSettings
    {
        public string RootFolder { get; set; } = "";
        public string Prefix { get; set; } = "SYS";
        public string FileFilter { get; set; } = "*.pdf";
        public bool SearchSubfolders { get; set; } = true;
        public string OcrLanguage { get; set; } = "eng";
        public bool ExportCsvAndJson { get; set; } = false;
        public int MaxPagesPerPdf { get; set; } = 0; // 0 = all pages

        // Patterns used to pull the document reference and subject out of the first page.
        public string UrRefPattern { get; set; } = @"ur\s+Ref\.?\s*[:=]?\s*([^\r\n]+)";

        // Matches the start of the subject line; the rest of that line is captured after it.
        public string SubjectPattern { get; set; } = @"^\s*Subject\s*[:=]?\s*";

        public string[] SignaturePatterns { get; set; } = new[]
        {
            @"^\s*Yours\s+faithfully[,\.]?\s*$",
            @"^\s*Yours\s+sincerely[,\.]?\s*$",
            @"^\s*Regards[,\.]?\s*$",
            @"^\s*Best\s+regards[,\.]?\s*$",
            @"^\s*Sincerely[,\.]?\s*$"
        };

        private static string SettingsDir =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PDFOCRExtractor");

        public static string SettingsPath => Path.Combine(SettingsDir, "settings.json");

        public static AppSettings Load()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    var loaded = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(SettingsPath));
                    if (loaded != null)
                    {
                        if (loaded.SignaturePatterns == null || loaded.SignaturePatterns.Length == 0)
                        {
                            loaded.SignaturePatterns = new AppSettings().SignaturePatterns;
                        }
                        return loaded;
                    }
                }
            }
            catch
            {
                // Corrupt or unreadable settings: fall back to defaults.
            }

            return new AppSettings();
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(SettingsDir);
                var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(SettingsPath, json);
            }
            catch
            {
                // Saving settings should never break extraction.
            }
        }
    }
}
