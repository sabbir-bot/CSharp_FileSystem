using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp_Final
{
    public class UserInterface
    {
        public static void HomePage()
        {
            Console.WriteLine("\n-------------------- Home Page --------------------\n\nPlease Select Your Desired Operation...\n");

            Console.WriteLine("1.Oranize Files\n2.Search Files\n3.Split a File\n0.Exit\n");

            Console.Write("Enter corresponding number of your Operation (int input) : ");

            int input = int.Parse(Console.ReadLine());

            if(input > 3 || input < 0) {
                Console.WriteLine("\nInvalid Input !!!\nStarting Home Page.........");

                Thread.Sleep(1000);

                Console.Clear();
                HomePage();
            }

            FileSystem.CallOperation(input);

        }

        public static void OrganizerPage()
        {
            Console.Write("\n-------------------- Oranizer Page --------------------\n\nEnter the Directory Path : ");

        }

        public static void SearchPage()
        {
            Console.Write("\n-------------------- Search Operation Page --------------------\n\nEnter the Directory Path : ");
        }

        public static void SplitPage()
        {
            Console.Write("\n-------------------- Split Operation Page --------------------\n\nEnter the File Path : ");
        }
        public static void BackToHomeOrExit()
        {
            Console.Write("\n1.Back to Home \n0. Exit\n\nEnter Next Action : ");


            int input = int.Parse(Console.ReadLine());

            if(input == 0) Environment.Exit(0);

            if (input == 1 || (input != 0  && input != 0))
            {
                if (input != 1 && input != 0) Console.WriteLine("\nInvalid Input !!!");

                Console.WriteLine("\nStarting Home Page.........");

                Thread.Sleep(1000);

                Console.Clear();
                HomePage();
            }

        }

    }
}
