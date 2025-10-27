using System;

class Program
{
    static void Main()
    {
        // Take two numbers as input
        Console.Write("Enter the first number: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter the second number: ");
        double num2 = Convert.ToDouble(Console.ReadLine());

        // Perform operations
        double addition = num1 + num2;
        double subtraction = num1 - num2;
        double multiplication = num1 * num2;
        string division;

        // Handle division safely
        if (num2 != 0)
        {
            division = (num1 / num2).ToString();
        }
        else
        {
            division = "undefined (cannot divide by zero)";
        }

        // Display results
        Console.WriteLine("\n--- Results ---");
        Console.WriteLine($"Addition: {num1} + {num2} = {addition}");
        Console.WriteLine($"Subtraction: {num1} - {num2} = {subtraction}");
        Console.WriteLine($"Multiplication: {num1} × {num2} = {multiplication}");
        Console.WriteLine($"Division: {num1} ÷ {num2} = {division}");
    }
}