//using System;
//class FindSecondLargestNumber
//{
//    public static void Main()
//    {
//        int[] arr = new int[] { 34, 12, 45, 77, 12, 44, 65 };

//        int firstMaxNumber = int.MinValue;
//        int secondMaxNumber = int.MinValue;

//        foreach (var item in arr)
//        {
//            if (item > firstMaxNumber)
//            {
//                secondMaxNumber = firstMaxNumber;
//                firstMaxNumber = item;
//            }
//            else if (item > secondMaxNumber && item != firstMaxNumber)
//            {
//                secondMaxNumber = item;
//            }
//        }

//        if (secondMaxNumber == int.MinValue)
//        {
//            Console.WriteLine("There is no second Largest Number");
//        }
//        else
//        {
//            Console.WriteLine($"Second Largest Number : {secondMaxNumber}");
//        }
//    }
//}