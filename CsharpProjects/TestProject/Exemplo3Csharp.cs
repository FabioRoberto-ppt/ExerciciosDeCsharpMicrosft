using System;
using System.Security.Cryptography.X509Certificates;

namespace ConsoleApp
{
    internal class Exemplo3Csharp
    {
        public static void Main(string[] args)
        {
            string[] orderIDs = { "B123", "C234", "A345", "C15", "B177", "G3003", "C235", "B179" };

            foreach (string orderID in orderIDs)
            {
                if (orderID.StartsWith("B"))
                {
                    Console.WriteLine(orderID);
                }
            }
        }
    }
}