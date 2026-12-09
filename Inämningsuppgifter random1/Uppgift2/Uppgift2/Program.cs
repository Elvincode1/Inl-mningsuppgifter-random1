
using System;

namespace Uppgift2
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] färger = {"Röd","Blå","Grön","Gul","Lila","Orange","Rosa","Svart","Vit","Brun"};

            Random slump = new Random();

            Console.WriteLine("Hur många färger vill du slumpa?");
            int antal = int.Parse(Console.ReadLine());

            for (int i = 0; i < antal; i++)
            {
                int nummer = slump.Next(0, färger.Length);

                Console.WriteLine(färger[nummer]);
            }
        }
    }
}
