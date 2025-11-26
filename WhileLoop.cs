using System;

namespace WhileLoop
{
    internal class WhileLoop
    {
        static void Main()
        {
            int number = 0;

            // Ask the user until they enter a number greater than 100
            while (number <= 100)
            {
                Console.Write("Enter a number greater than 100: ");
                number = int.Parse(Console.ReadLine());
            }

            // Print all numbers between 1 and the provided number
            int i = 1;
            while (i <= number)
            {
                Console.WriteLine(i);
                i++;
            }
        }
    }
}
