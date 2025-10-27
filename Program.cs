using System;

class Program
{
    static void Main()
    {
        // Take 3 numbers as input from user
        Console.Write("Enter first number: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter second number: ");
        double num2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter third number: ");
        double num3 = Convert.ToDouble(Console.ReadLine());

        double largest;

        // Compare using if-else
        if (num1 >= num2 && num1 >= num3)
        {
            largest = num1;
        }
        else if (num2 >= num1 && num2 >= num3)
        {
            largest = num2;
        }
        else
        {
            largest = num3;
        }

        // Display result
        Console.WriteLine($"\nThe largest number is: {largest}");
    }
}