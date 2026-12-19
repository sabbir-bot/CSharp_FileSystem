using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp_Final
{
    public class Search
    {
        public static void Searcher()
        {
            UserInterface.SearchPage();
            
            string folderpath = Console.ReadLine();

            var filesofFolder = Directory.GetFiles(folderpath);


            string[] TextFiles = Directory.GetFiles(folderpath, "*.txt", SearchOption.AllDirectories);

            Console.WriteLine("\n-------------txt Files Of the Directory---------\n");
            foreach (var file in TextFiles)
                Console.WriteLine(Path.GetFileName(file));

            Console.Write("\nEnter the Word You are Searching for : ");

            string word = Console.ReadLine();

            Console.WriteLine("\n------------- Seaching Of the---------\n");
            foreach (var file in TextFiles)
            {
                string content = File.ReadAllText(file);

                if (content.Contains(word, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"Found in: {Path.GetFileName(file)}");
                }
            }

            UserInterface.BackToHomeOrExit();

        }
    }
}
