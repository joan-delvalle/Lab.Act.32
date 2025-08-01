using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act._32
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a capital letter (A–Z): ");
                string input = Console.ReadLine();

                if (string.IsNullOrEmpty(input) || input.Length != 1 || input[0] < 'A' || input[0] > 'Z')
                {
                    Console.WriteLine("Invalid input. Please enter a single capital letter (A–Z).");
                    return;
                }

                char endLetter = input[0];

                for (char row = 'A'; row <= endLetter; row++)
                {
 
                    for (char ch = 'A'; ch <= row; ch++)
                    {
                        Console.Write(ch);
                    }
                    Console.WriteLine();
                }
            
        }

    }

}
