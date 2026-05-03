//using System;
//class DigitsSum
//{
//    public static void Main()
//    {
//        Console.WriteLine("Enter a number: ");
//        string? input = Console.ReadLine();

//        if (string.IsNullOrWhiteSpace(input))
//        {
//            Console.WriteLine("Input should be empty");
//            return;
//        }

//        if (int.TryParse(input, out int number))
//        {
//            Console.WriteLine($"Sum of SumOfDigits:{SumOfDigits(number)}");
//        }

//    }

//    public static int SumOfDigits(int n)
//    {
//        int sum = 0;

//        while (n > 0)
//        {
//            int result = n % 10;
//            sum = sum + result;

//            n = n / 10;
//        }

//        return sum;
//    }
//}

