using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace PDFOCRExtractor
{
    public class ExportPageRow
    {
        public string FileName { get; set; } = "";
        public string RelativePath { get; set; } = "";
        public int PageNumber { get; set; }
        public string ExtractedText { get; set; } = "";
        public float Confidence { get; set; }
        public string Source { get; set; } = "";
    }

    public class ExportStructuredRow
    {
        public string FileName { get; set; } = "";
        public string RelativePath { get; set; } = "";
        public string DocumentName { get; set; } = "";
        public string Subject { get; set; } = "";
        public bool SignatureReached { get; set; }
        public int LinesExtracted { get; set; }
        public int SourcePage { get; set; }
        public float Confidence { get; set; }
    }

    /// <summary>
    /// Writes the same data as the Excel workbook to CSV and JSON files next to it.
    /// </summary>
    public static class Exporters
    {
        public static string PagesCsvPath(string excelPath) =>
            Path.Combine(Path.GetDirectoryName(excelPath) ?? "", Path.GetFileNameWithoutExtension(excelPath) + "_pages.csv");

        public static string StructuredCsvPath(string excelPath) =>
            Path.Combine(Path.GetDirectoryName(excelPath) ?? "", Path.GetFileNameWithoutExtension(excelPath) + "_structured.csv");

        public static string JsonPath(string excelPath) =>
            Path.ChangeExtension(excelPath, ".json");

        public static void ExportCsv(string pagesCsvPath, string structuredCsvPath,
            List<ExportPageRow> pages, List<ExportStructuredRow> structured)
        {
            var pagesCsv = new StringBuilder();
            pagesCsv.AppendLine("Source File,Relative Path,Page Number,Extracted Text,Confidence,Source");
            foreach (var p in pages)
            {
                pagesCsv.AppendLine(string.Join(",",
                    Csv(p.FileName),
                    Csv(p.RelativePath),
                    p.PageNumber.ToString(),
                    Csv(p.ExtractedText),
                    p.Confidence.ToString("0.00"),
                    Csv(p.Source)));
            }
            File.WriteAllText(pagesCsvPath, pagesCsv.ToString(), new UTF8Encoding(true));

            var structuredCsv = new StringBuilder();
            structuredCsv.AppendLine("Source File,Relative Path,Document Name,Subject,Signature Reached,Lines Extracted,Source Page,Confidence");
            foreach (var s in structured)
            {
                structuredCsv.AppendLine(string.Join(",",
                    Csv(s.FileName),
                    Csv(s.RelativePath),
                    Csv(s.DocumentName),
                    Csv(s.Subject),
                    s.SignatureReached ? "Yes" : "No",
                    s.LinesExtracted.ToString(),
                    s.SourcePage.ToString(),
                    s.Confidence.ToString("0.00")));
            }
            File.WriteAllText(structuredCsvPath, structuredCsv.ToString(), new UTF8Encoding(true));
        }

        public static void ExportJson(string jsonPath, List<ExportPageRow> pages, List<ExportStructuredRow> structured)
        {
            var payload = new
            {
                exportedAt = DateTime.Now,
                pages = pages,
                structured = structured
            };

            var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonPath, json, new UTF8Encoding(false));
        }

        private static string Csv(string? value)
        {
            value ??= "";
            if (value.Contains('"') || value.Contains(',') || value.Contains('\n') || value.Contains('\r'))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }
            return value;
        }
    }
}
