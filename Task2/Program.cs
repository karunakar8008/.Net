using System;

class Program
{
    static void Main()
    {
        // Take a number as input from user
        Console.Write("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());

        // Check if even or odd using modulo operator
        if (number % 2 == 0)
        {
            Console.WriteLine($"\n{number} is an even number.");
        }
        else
        {
            Console.WriteLine($"\n{number} is an odd number.");
        }
    }
}