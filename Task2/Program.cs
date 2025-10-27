using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Even numbers from 1 to 20:\n");

        // Using for loop to print even numbers
        for (int i = 1; i <= 20; i++)
        {
            if (i % 2 == 0)
            {
                Console.WriteLine(i);
            }
        }
    }
}
