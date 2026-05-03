//using System;
//class MaxWordCount
//{
//    static void Main(string[] args)
//    {

//        string statement = "dotnet is run dotnet is fast dotnet is cross-platform";

//        string[] words = statement.Split(' ');

//        Dictionary<string, int> wordCount = new Dictionary<string, int>();

//        foreach (var word in words)
//        {
//            if (wordCount.ContainsKey(word))
//            {
//                wordCount[word]++;
//            }
//            else
//            {
//                wordCount[word] = 1;
//            }
//        }
//        int maxCount = 0;
//        string? maxWord = "";

//        foreach (var item in wordCount)
//        {
//            if (item.Value > maxCount)
//            {
//                maxCount = item.Value;
//                maxWord = item.Key;
//            }
//        }
//        Console.WriteLine($"Max word: {maxWord} with count: {maxCount}");
//    }
//}