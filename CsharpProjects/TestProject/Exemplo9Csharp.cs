using System;
using System.Security.Cryptography.X509Certificates;

namespace ConsoleApp
{
    internal class Exemplo9Csharp
    {
        public static void Main(string[] args)
        {
            int[] numbers = { 4, 8, 15, 16, 23, 42 };

            int total = 0;   // inicializa fora
            bool found = false;  // também fora

            foreach (int number in numbers)
            {
                total += number;

                if (number == 42)
                {
                    found = true;
                }
            }

            if (found)
            {
                Console.WriteLine("Set contains 42");
            }

            Console.WriteLine($"Total: {total}");

        }
    }
}