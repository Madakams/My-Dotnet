//using System;
//class Program
//{
//    public static void Main()
//    {
//        Console.WriteLine("Enter a Number: ");
//        string? number = Console.ReadLine();

//        if (string.IsNullOrWhiteSpace(number))
//        {
//            Console.WriteLine("Number should not empty. Please enter a number");
//            return;
//        }
//        if (number.Length < 2)
//        {
//            Console.WriteLine("Number should be at least 2 digits. Please enter a number");
//            return;
//        }
//        if (int.TryParse(number, out int n))
//        {
//            Console.WriteLine($"ReverseNumber: {ReverseNumber(n)}");
//        }
//    }

//    public static int ReverseNumber(int n)
//    {
//        int reversed = 0;

//        while (n > 0)
//        {
//            int result = n % 10;

//            reversed = reversed * 10 + result;

//            n = n / 10;
//        }

//        return reversed;
//    }
//}