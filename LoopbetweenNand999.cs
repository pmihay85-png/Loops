using System;

namespace BonusTaskLoops
{
    internal class BonusTaskLoops
    {
        static void Main()
        {
            Console.WriteLine("Enter a starting number between -1000 and 999: ");
            int N = int.Parse(Console.ReadLine()!);

            //Loop from N to 999
            for (int i = N; i <= 999; i++)
            {
                // Skip negative numbers
                if (i < 0)
                {
                    continue;
                }

                // Print even numbers   
                if (i % 2 == 0)
                {
                    Console.WriteLine(i);
                }
                else
                {
                    continue;

                }

            }
        }
    }

}


