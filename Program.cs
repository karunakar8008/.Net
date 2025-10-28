using System;

class Program
{
    static void Main()
    {
        // Create an integer array of size 5
        int[] numbers = new int[5];

        Console.WriteLine("Enter 5 integers:");

        // Take input from user
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write($"Element {i + 1}: ");
            numbers[i] = Convert.ToInt32(Console.ReadLine());
        }

        // Display the entered numbers
        Console.WriteLine("\nYou entered:");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.WriteLine($"Element {i + 1}: {numbers[i]}");
        }
    }
}
