using System;
using System.Security.Cryptography.X509Certificates;

namespace ConsoleApp
{
    internal class Exemplo7Csharp
    {
        public static void Main(string[] args)
        {
            bool flag = true;
            int value = 0;
            if (flag)
            {
                Console.WriteLine($"Dentro do bloco de código: {value}");
            }
            
            value = 10;
            Console.WriteLine($"Fora do blodo de código: {value}");

        }
    }
}