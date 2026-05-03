//using System;
//class program
//{
//    public static void Main()
//    {
//        int[] arr = new int[] { 1, 2, 3, 4, 5 };

//        int firstSmallestNumber = int.MaxValue;
//        int secondSmallestNumber = int.MaxValue;

//        foreach (var item in arr)
//        {
//            if (item < firstSmallestNumber)
//            {
//                secondSmallestNumber = firstSmallestNumber;
//                firstSmallestNumber = item;
//            }
//            else if (item < secondSmallestNumber && item != firstSmallestNumber)
//            {
//                secondSmallestNumber = item;
//            }
//        }
//        if (secondSmallestNumber == int.MaxValue)
//        {
//            Console.WriteLine("There is no second smallest number in the array.");
//        }
//        else
//        {
//            Console.WriteLine($"The second smallest number in the array is: {secondSmallestNumber}");
//        }
//    }
//}