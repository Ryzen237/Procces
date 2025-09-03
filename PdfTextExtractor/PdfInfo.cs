namespace PdfTextExtractor
{
    public class PdfInfo
    {
        public int NumberOfPages { get; set; }
        public string FileName { get; set; } = string.Empty;
        public long FileSize { get; set; }

        public override string ToString()
        {
            return $"Fichier: {FileName}\nNombre de pages: {NumberOfPages}\nTaille: {FileSize / 1024.0:F2} KB";
        }
    }
}