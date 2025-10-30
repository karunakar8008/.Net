using System;

namespace Day6
{
    class MatrixTranspose
    {
        static void Main(string[] args)
        {
            int[,] matrix = new int[2, 2];
            int[,] transpose = new int[2, 2];

            Console.WriteLine("Enter elements for a 2x2 matrix:");

            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.Write($"Element [{i},{j}]: ");
                    matrix[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            Console.WriteLine("\nOriginal Matrix:");
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }

            // Transpose logic
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    transpose[i, j] = matrix[j, i];
                }
            }

            Console.WriteLine("\nTransposed Matrix:");
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.Write(transpose[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
    }
}
