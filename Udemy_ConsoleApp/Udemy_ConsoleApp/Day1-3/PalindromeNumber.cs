//using System;
//class ParindromeNumber  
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
//            Palindrome(n);
//        }
//    }

//    public static void Palindrome(int n)
//    {
//        int reversed = 0;
//        int original = n;

//        while (n > 0)
//        {
//            int result = n % 10;

//            reversed = reversed * 10 + result;

//            n = n / 10;
//        }
//        if (original == reversed)
//        {
//            Console.WriteLine("The number is a palindrome.");
//        }
//        else
//        {
//            Console.WriteLine("The number is not a palindrome.");
//        }
//    }
//}