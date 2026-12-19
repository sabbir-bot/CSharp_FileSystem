using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp_Final
{
    public class Organize
    {
        public static void Organizer()
        {
            UserInterface.OrganizerPage();

            string folderpath = Console.ReadLine();

            var filesofFolder = Directory.GetFiles(folderpath);

            foreach (var file in filesofFolder)
            {
                string Extention = Path.GetExtension(file);

                if (string.IsNullOrEmpty(Extention)) continue;

                string folderName = Extention.TrimStart('.').ToUpper();

                string destinationFolder = Path.Combine(folderpath, folderName);

                Directory.CreateDirectory(destinationFolder);

                string fileName = Path.GetFileName(file);

                string destinationPath = Path.Combine(destinationFolder, fileName);

                File.Move(file, destinationPath);
            }

            Console.WriteLine("\n-------Folder Strcture-------\n");

            var Directories = Directory.GetDirectories(folderpath);


            foreach (var directory in Directories)
            {
                Console.WriteLine(">" + Path.GetFileName(directory));

                var childPath = Path.Combine(folderpath, directory);

                var files = Directory.GetFiles(childPath);
                foreach (var file in files)
                {
                    Console.WriteLine("->" + Path.GetFileName(file));
                }
                Console.WriteLine();
            }

            UserInterface.BackToHomeOrExit();
            
        }
    }
}
