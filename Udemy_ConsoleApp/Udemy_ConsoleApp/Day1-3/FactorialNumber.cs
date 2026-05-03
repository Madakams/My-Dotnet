using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Udemy_ConsoleApp.Day1_3
{
    internal class FactorialNumber
    {
        public static void Main()
        {
            Console.WriteLine("Enter a Number: ");
            int input = int.Parse(Console.ReadLine());
            Console.Write("Factorial Number is: " + Factorial(input));
        }

        public static int Factorial(int number)
        {
            int factorial = 1;

            if (number == 0)
            {
                return 1;
            }
            for(int i =1;i<=number; i++)
            {
                factorial = factorial * i;
            }
            return factorial;
        }
    }
}

