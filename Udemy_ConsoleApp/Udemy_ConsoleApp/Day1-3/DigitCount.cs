//using System;
//class Program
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

//        if (!int.TryParse(input, out int number))
//        {
//            Console.WriteLine("Invalid input");
//        }
//        Console.WriteLine($"CountOfDigits:{CountOfDigits(number)}");
//    }

//    public static int CountOfDigits(int n)
//    {
//        int count = 0;

//        while (n > 0)
//        {
//            int result = n % 10;

//            n = n / 10;

//            count++;
//        }

//        return count;
//    }
//}

