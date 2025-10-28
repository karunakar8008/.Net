using System;

class Program
{
    static void Main()
    {
        // Create an array of integers
        int[] numbers = new int[5];

        Console.WriteLine("Enter 5 integers:");

        // Take input from the user
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write($"Element {i + 1}: ");
            numbers[i] = Convert.ToInt32(Console.ReadLine());
        }

        // Calculate sum of all elements
        int sum = 0;
        for (int i = 0; i < numbers.Length; i++)
        {
            sum += numbers[i];
        }

        // Display result
        Console.WriteLine($"\nThe sum of all elements is: {sum}");
    }
}