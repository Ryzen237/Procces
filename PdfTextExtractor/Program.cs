namespace PdfTextExtractor;

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Analyseur de PDF ===");

        while (true)
        {
            Console.Write("\nEntrez le chemin du fichier PDF (ou 'exit' pour quitter) : ");
            string? filePath = Console.ReadLine();

            if (string.IsNullOrEmpty(filePath) || filePath.ToLower() == "exit")
                break;

            if (!File.Exists(filePath))
            {
                Console.WriteLine("Erreur: Le fichier n'existe pas.");
                continue;
            }

            try
            {
                var analyzer = new PdfAnalyzer(filePath);
                
                // Afficher les informations du PDF
                Console.WriteLine("\nInformations du PDF:");
                Console.WriteLine(analyzer.GetPdfInfo());

                // Extraire et afficher le texte
                Console.WriteLine("\nExtraction du texte en cours...");
                string text = analyzer.ExtractText();
                Console.WriteLine("\nContenu du PDF:");
                Console.WriteLine(text);

                // Option pour sauvegarder le texte
                Console.Write("\nVoulez-vous sauvegarder le texte extrait dans un fichier? (o/n): ");
                if (Console.ReadLine()?.ToLower() == "o")
                {
                    string outputPath = Path.ChangeExtension(filePath, "txt");
                    File.WriteAllText(outputPath, text);
                    Console.WriteLine($"Texte sauvegardé dans : {outputPath}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Une erreur est survenue: {ex.Message}");
            }
        }

        Console.WriteLine("\nMerci d'avoir utilisé l'analyseur de PDF!");
    }
}
