using System;

class Program
{
    // Function to add two integers and return the sum
    static int AddNumbers(int a, int b)
    {
        return a + b;
    }

    static void Main()
    {
        Console.WriteLine("Demonstrating AddNumbers function:\n");

        // Call the function with different values
        Console.WriteLine($"Sum of 5 and 10 = {AddNumbers(5, 10)}");
        Console.WriteLine($"Sum of -3 and 7 = {AddNumbers(-3, 7)}");
        Console.WriteLine($"Sum of 100 and 250 = {AddNumbers(100, 250)}");
        Console.WriteLine($"Sum of 0 and 15 = {AddNumbers(0, 15)}");
    }
}