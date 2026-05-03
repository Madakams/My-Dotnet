//using System;
//class EvenOrOdd
//{
//    public static void Main()
//    {
//        Console.WriteLine("Enter a Number: ");
//        string? input = Console.ReadLine();

//        if (string.IsNullOrWhiteSpace(input))
//        {
//            Console.WriteLine("Number should be empty. Please enter a number and try");
//        }

//        if (int.TryParse(input, out int result))
//        {
//            Console.WriteLine($"Reverse Number : {ReverseNumber(result)}");
//        }

//    }
//    public static int ReverseNumber(int number)
//    {
//        int reversed = 0;
//        while (number > 0)
//        {
//            int result = number % 10;

//            reversed = reversed * 10 + result;
//            number = number / 10;

//        }
//        return reversed;
//    }
//}