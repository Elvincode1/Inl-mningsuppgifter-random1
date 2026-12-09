using System;
namespace Uppgift1
{
    class Program
    {
        static void Main(string[] args)
        {
            Random Poäng = new Random();
            Console.WriteLine("Hur många spelare är det som deltar?");
            int spelare = int.Parse(Console.ReadLine());
            int[] Deltagare = new int[spelare];

            for (int i = 0; i < spelare; i++)
            {
                Deltagare[i] = Poäng.Next(0, 101);
                Console.WriteLine("Poängen för spelare " + (i + 1) + ": " + Deltagare[i]);
            }

            Array.Sort(Deltagare);
            Array.Reverse(Deltagare);


            Console.WriteLine("Högsta poäng var " + Deltagare[0]);
        }
    }
}