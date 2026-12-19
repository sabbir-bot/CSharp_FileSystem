using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp_Final
{
    public class Split
    {
        public static void Splitter()
        {
            UserInterface.SplitPage();
            
            string filepath = Console.ReadLine();

            Console.Write("\n-- Select Split Size Format --\n\n1.MB 2.KB 3.Bytes\n\nEnter the Format : ");

            var Format = int.Parse(Console.ReadLine());

            Console.Write("\nEnter Split Size : ");
            var splitSize = long.Parse(Console.ReadLine());

            Console.WriteLine($"\nSpliting in {splitSize} {(Format == 1 ? "MB" : (Format == 2 ? "KB" : "Bytes"))} Files .\n");

            splitSize = (Format == 1 ? splitSize * 1024 * 1024 : (Format == 2 ? splitSize * 1024 : splitSize));

            var fileName = Path.GetFileName(filepath);
            var directoryName = Path.GetDirectoryName(filepath);

            var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filepath);
            var fileExtension = Path.GetExtension(filepath);

            using (FileStream input = new FileStream(filepath, FileMode.Open, FileAccess.Read))
            {
                var bufferSize = (Format == 1 ? 1024 * 1024 : (Format == 2 ? 1024 : 0));

                byte[] buffer = new byte[bufferSize];

                int part = 1;
                var byteRemain = input.Length;

                while (byteRemain > 0)
                {
                    string outputPath = Path.Combine(directoryName, $"{fileNameWithoutExtension} ({part}){fileExtension}");

                    var bytesToWrite = Math.Min(byteRemain, splitSize);

                    using (FileStream output = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        var written = 0;

                        while (written < bytesToWrite)
                        {
                            int bytesToRead = (int)Math.Min(buffer.Length, bytesToWrite - written);

                            var read = input.Read(buffer, 0, bytesToRead);

                            if (read == 0) break;

                            output.Write(buffer, 0, read);

                            written += read;
                        }
                    }
                    Console.WriteLine($"Created : {Path.GetFileName(outputPath)}");

                    byteRemain -= bytesToWrite;

                    part++;

                }

            }

            UserInterface.BackToHomeOrExit();
        }

    }
}
