using System;
namespace Uppgift4
{
    class Program
    {
        static void Main(string[] args)
        {
            Random slump = new Random();

            Console.WriteLine("Hur många lotter ska dras?");
            int antal = int.Parse(Console.ReadLine());

            int[] lotter = new int[antal];

            for (int i = 0; i < lotter.Length; i++)
            {
                lotter[i] = slump.Next(1,1001);

                for (int j = 0; j < i; j++)
                {
                    if (lotter[j] == lotter[i])
                    {
                        i--;
                    }

                }
            }

            for (int i = 0; i < lotter.Length; i++)
            {
                Console.WriteLine("Dragen lott: " + lotter[i]);
            }
        }
    }
}