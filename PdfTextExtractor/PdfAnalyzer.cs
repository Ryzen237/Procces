using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using System.Text;

namespace PdfTextExtractor
{
    public class PdfAnalyzer
    {
        private string _filePath;

        public PdfAnalyzer(string filePath)
        {
            _filePath = filePath;
        }

        public string ExtractText()
        {
            var text = new StringBuilder();

            try
            {
                using (var pdfReader = new PdfReader(_filePath))
                using (var pdfDocument = new PdfDocument(pdfReader))
                {
                    for (int page = 1; page <= pdfDocument.GetNumberOfPages(); page++)
                    {
                        var strategy = new LocationTextExtractionStrategy();
                        string pageText = iText.Kernel.Pdf.Canvas.Parser.PdfTextExtractor.GetTextFromPage(pdfDocument.GetPage(page), strategy);
                        text.AppendLine($"=== Page {page} ===");
                        text.AppendLine(pageText);
                    }
                }
            }
            catch (Exception ex)
            {
                text.AppendLine($"Erreur lors de l'extraction du texte: {ex.Message}");
            }

            return text.ToString();
        }

        public PdfInfo GetPdfInfo()
        {
            try
            {
                using (var pdfReader = new PdfReader(_filePath))
                using (var pdfDocument = new PdfDocument(pdfReader))
                {
                    return new PdfInfo
                    {
                        NumberOfPages = pdfDocument.GetNumberOfPages(),
                        FileName = Path.GetFileName(_filePath),
                        FileSize = new FileInfo(_filePath).Length
                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur lors de la lecture des informations du PDF: {ex.Message}");
            }
        }
    }
}