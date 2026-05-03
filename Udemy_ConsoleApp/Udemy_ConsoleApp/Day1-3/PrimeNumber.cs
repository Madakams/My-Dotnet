//using System;
//class PrimeNumber
//{
//    public static void Main()
//    {
//        Console.WriteLine("Enter a Number");
//        string? input = Console.ReadLine();

//        if ((string.IsNullOrEmpty(input)) || (string.IsNullOrEmpty(input)))
//        {
//            Console.WriteLine("Input should be empty or whiteSpace");
//            return;
//        }
//        if (!int.TryParse(input, out int number))
//        {
//            Console.WriteLine("Invalid Input. Please enter valid number");
//            return;
//        }
//        Console.WriteLine(IsPrime(number) ? "Prime Number" : "Not Prime Number");
//    }

//    public static bool IsPrime(int number)
//    {
//        if (number <= 1)
//        {
//            Console.WriteLine("Number should be 1 or negative number");
//            return false;
//        }
//        for (int i = 2; i <= Math.Sqrt(number); i++)
//        {
//            if (number % i == 0)
//            {
//                return false;
//            }


//        }
//        return true;
//    }
//}