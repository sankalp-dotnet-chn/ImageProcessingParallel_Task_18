using System;
using System.Drawing; 
using System.IO;
using System.Threading.Tasks;
namespace ImageProcessingParallel
{
    class Program
    {
        static void Main(string[] args)
        {
            string inputFolder = @"C:\Images\Input";    
            string outputFolder = @"C:\Images\Output";   

            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            string[] imageFiles = Directory.GetFiles(inputFolder, "*.*", SearchOption.AllDirectories);

            Console.WriteLine($"Found {imageFiles.Length} images. Starting parallel processing...\n");

            Parallel.ForEach(imageFiles, (filePath) =>
            {
                try
                {
                    using (Image image = Image.FromFile(filePath))
                    {
                        int thumbnailWidth = 150;
                        int thumbnailHeight = 150;

                        using (Image thumbnail = image.GetThumbnailImage(thumbnailWidth, thumbnailHeight, () => false, IntPtr.Zero))
                        {
                            string fileName = Path.GetFileName(filePath);
                            string outputFilePath = Path.Combine(outputFolder, fileName);
                            thumbnail.Save(outputFilePath);
                            Console.WriteLine($"Processed: {fileName}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing {filePath}: {ex.Message}");
                }
            });

            Console.WriteLine("\nAll images have been processed successfully!");
        }
    }
}
