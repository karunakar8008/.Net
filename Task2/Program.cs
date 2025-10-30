using System;

namespace Day5
{
    class MatrixRowSum
    {
        static void Main(string[] args)
        {
            int[,] matrix = new int[2, 2];

            Console.WriteLine("Enter elements for a 2x2 matrix:");

            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.Write($"Element [{i},{j}]: ");
                    matrix[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            Console.WriteLine("\nMatrix:");
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }

            Console.WriteLine("\nSum of each row:");
            for (int i = 0; i < 2; i++)
            {
                int rowSum = 0;
                for (int j = 0; j < 2; j++)
                {
                    rowSum += matrix[i, j];
                }
                Console.WriteLine($"Row {i + 1} sum = {rowSum}");
            }
        }
    }
}
