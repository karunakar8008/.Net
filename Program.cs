using System;

class Program
{
    // --- Method for Addition ---
    static double Add(double a, double b) => a + b;

    // --- Method for Subtraction ---
    static double Subtract(double a, double b) => a - b;

    // --- Method for Multiplication ---
    static double Multiply(double a, double b) => a * b;

    // --- Method for Division ---
    static double Divide(double a, double b)
    {
        if (b == 0)
        {
            Console.WriteLine("Error: Cannot divide by zero!");
            return double.NaN;
        }
        return a / b;
    }

    // --- Method for Power ---
    static double Power(double a, double b) => Math.Pow(a, b);

    // --- Method to Reverse a Number ---
    static int ReverseNumber(int num)
    {
        int reversed = 0;
        while (num != 0)
        {
            int digit = num % 10;
            reversed = reversed * 10 + digit;
            num /= 10;
        }
        return reversed;
    }

    static void Main()
    {
        int choice;
        do
        {
            Console.WriteLine("\n==== MENU-DRIVEN CALCULATOR ====");
            Console.WriteLine("1. Addition");
            Console.WriteLine("2. Subtraction");
            Console.WriteLine("3. Multiplication");
            Console.WriteLine("4. Division");
            Console.WriteLine("5. Power");
            Console.WriteLine("6. Reverse a Number");
            Console.WriteLine("7. Exit");
            Console.Write("Enter your choice (1-7): ");
            choice = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    Console.Write("Enter first number: ");
                    double add1 = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Enter second number: ");
                    double add2 = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine($"Result: {Add(add1, add2)}");
                    break;

                case 2:
                    Console.Write("Enter first number: ");
                    double sub1 = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Enter second number: ");
                    double sub2 = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine($"Result: {Subtract(sub1, sub2)}");
                    break;

                case 3:
                    Console.Write("Enter first number: ");
                    double mul1 = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Enter second number: ");
                    double mul2 = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine($"Result: {Multiply(mul1, mul2)}");
                    break;

                case 4:
                    Console.Write("Enter numerator: ");
                    double div1 = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Enter denominator: ");
                    double div2 = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine($"Result: {Divide(div1, div2)}");
                    break;

                case 5:
                    Console.Write("Enter base number: ");
                    double baseNum = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Enter exponent: ");
                    double exp = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine($"Result: {Power(baseNum, exp)}");
                    break;

                case 6:
                    Console.Write("Enter an integer to reverse: ");
                    int num = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine($"Reversed Number: {ReverseNumber(num)}");
                    break;

                case 7:
                    Console.WriteLine("Exiting program... Thank you!");
                    break;

                default:
                    Console.WriteLine("Invalid choice! Please try again.");
                    break;
            }

        } while (choice != 7);
    }
}