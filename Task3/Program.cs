using System;

class Program
{
    // Function to return the square of a number
    static int Square(int n)
    {
        return n * n;
    }

    static void Main()
    {
        // Take input from user
        Console.Write("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());

        // Call the function and display the result
        int result = Square(number);
        Console.WriteLine($"\nThe square of {number} is {result}");
    }
}