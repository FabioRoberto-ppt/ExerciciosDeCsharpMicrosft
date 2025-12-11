using System;
using System.Security.Cryptography.X509Certificates;

namespace ConsoleApp
{
    internal class Exemplo8Csharp
    {
        public static void Main(string[] args)
        {
            string name = "steve";
            if (name == "bob") Console.WriteLine("Found Bob");
            else if (name == "steve") Console.WriteLine("Found Steve");
            else Console.WriteLine("Found Chuck");

        }
    }
}