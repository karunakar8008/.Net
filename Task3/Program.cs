using System;

class Program
{
    static void Main()
    {
        // Create an integer array
        int[] numbers = new int[5];

        Console.WriteLine("Enter 5 integers:");

        // Take input from the user
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write($"Element {i + 1}: ");
            numbers[i] = Convert.ToInt32(Console.ReadLine());
        }

        // Initialize max with the first element
        int max = numbers[0];

        // Find the largest element
        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] > max)
            {
                max = numbers[i];
            }
        }

        // Display the result
        Console.WriteLine($"\nThe largest element in the array is: {max}");
    }
}