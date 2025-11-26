using System;

namespace DoWhileExample
{
    internal class DoWhileExample
    {
        static void Main()
        {
            string reply;

            do
            {
                Console.Write("Do you want to learn Spanish? (Y/N): ");
                reply = Console.ReadLine();
            }
            while (reply != "N");

            Console.WriteLine("You exited the loop.");
        }
    }
}
