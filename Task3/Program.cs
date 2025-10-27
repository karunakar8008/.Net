using System;

class Program
{
    static void Main()
    {
        // Take number input from user
        Console.Write("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine($"\nMultiplication Table of {number}:\n");

        // Print multiplication table up to 10
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"{number} x {i} = {number * i}");
        }
    }
}