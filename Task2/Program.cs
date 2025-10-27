using System;

class Program
{
    // Function to return the largest of three integers
    static int MaxOfThree(int a, int b, int c)
    {
        int max;

        if (a >= b && a >= c)
            max = a;
        else if (b >= a && b >= c)
            max = b;
        else
            max = c;

        return max;
    }

    static void Main()
    {
        Console.WriteLine("Testing MaxOfThree function:\n");

        // Test the function with different inputs
        Console.WriteLine($"Largest of (5, 10, 3) = {MaxOfThree(5, 10, 3)}");
        Console.WriteLine($"Largest of (25, 12, 25) = {MaxOfThree(25, 12, 25)}");
        Console.WriteLine($"Largest of (100, 200, 150) = {MaxOfThree(100, 200, 150)}");
        Console.WriteLine($"Largest of (-5, -1, -9) = {MaxOfThree(-5, -1, -9)}");
    }
}