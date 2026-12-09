
using System;

namespace Uppgift3
{
    class Program
    {
        static void Main(string[] args)
        {
            Random slump = new Random();

            Console.WriteLine("Hur många dagar vill du simulera?");
            int antal = int.Parse(Console.ReadLine());

            int summa = 0;

            for (int i = 0; i < antal; i++)
            {
                int temperatur = slump.Next(-20, 41);

                Console.WriteLine("Dag " + (i + 1) + ": " + temperatur + " grader");

                summa = summa + temperatur;
            }

            double medeltemperatur = (double)summa / antal;

            Console.WriteLine("Genomsnittstemperaturen är: " + medeltemperatur + " grader");
        }
    }
}
