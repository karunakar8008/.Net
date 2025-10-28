
using System;

namespace Test
{
    class Program
    {
        public void palindrome(int k)
        {
            int r, sum = 0, temp;
            temp = k;
            while (k > 0)
            {
                r = k % 10;
                sum = (sum * 10) + r;
                k = k / 10;
            }
            if (temp == sum)
            {
                Console.WriteLine("palindrome number");
            }
            else
            {
                Console.WriteLine("not palindrome");
            }
        }

        public void reverseString(string str)
        {
            char[] charArray = str.ToCharArray();
            Array.Reverse(charArray);
            Console.WriteLine(new string(charArray));
        }

        public void factorial(int n)
        {
            int fact = 1;
            for (int i = 1; i <= n; i++)
            {
                fact = fact * i;
            }
            Console.WriteLine("Factorial of " + n + " is: " + fact);
        }

        public void oddOrEven(int num)
        {
            if (num % 2 == 0)
            {
                Console.WriteLine(num + " is even");
            }
            else
            {
                Console.WriteLine(num + " is odd");
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number:");
            int num = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter a string:");
            string str = Console.ReadLine();
            Program p = new Program();
            p.palindrome(num); 
            p.reverseString(str);
            p.factorial(num);
            p.oddOrEven(num);
        }
    }
}