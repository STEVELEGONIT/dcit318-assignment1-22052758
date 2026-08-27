using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Grade_Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("Enter a numerical grade between 0 and 100 (or press 'e' to exit): ");
                string input = Console.ReadLine();

                if (input?.Trim().ToLower() == "e")
                {
                    Environment.Exit(0);
                }

                if (double.TryParse(input, out double grade) && grade >= 0 && grade <= 100)
                {
                    if (grade >= 90)
                        Console.WriteLine("Letter grade: A");
                    else if (grade >= 80)
                        Console.WriteLine("Letter grade: B");
                    else if (grade >= 70)
                        Console.WriteLine("Letter grade: C");
                    else if (grade >= 60)
                        Console.WriteLine("Letter grade: D");
                    else
                        Console.WriteLine("Letter grade: F");
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a numerical grade between 0 and 100.");
                }

                Console.WriteLine();
            }
        }
    }
}
