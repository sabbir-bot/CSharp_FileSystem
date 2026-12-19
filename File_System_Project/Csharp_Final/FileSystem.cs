using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp_Final
{
    public class FileSystem
    {
        public static void CallOperation(int input)
        {
            if (input == 0) Environment.Exit(0);

            else
            {
                Console.Clear();

                if (input == 1) Organize.Organizer();
                else if (input == 2) Search.Searcher();
                else Split.Splitter();
            }

        }
    }
}
