using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ticket_Price_Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("Enter your age (or press 'e' to exit): ");
                string input = Console.ReadLine();

                if (input?.ToLower() == "e")
                {
                    Environment.Exit(0);
                }

                if (int.TryParse(input, out int age))
                {
                    int ticketPrice = (age >= 65 || age <= 12) ? 7 : 10;
                    Console.WriteLine($"The ticket price is GHC{ticketPrice}");
                }
                else
                {
                    Console.WriteLine("Invalid age entered.");
                }

                Console.WriteLine();
            }
        }
    }
}
