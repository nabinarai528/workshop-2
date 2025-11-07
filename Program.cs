//Task 1
using System;
using System.Collections.Generic; // ✅ Needed for List and Dictionary

class Program
{
    static void Main()
    {
        string userName = "Nabina";
        int luckyNumber = 7;
        Console.WriteLine($"Hello, {userName}! Your lucky number is {luckyNumber}.");


        //Task 3
        byte b = 10;
        short s = 100;
        int i = 1000;
        long l = 100000L;
        float f = 10.5f;
        double d = 20.99;
        decimal dec = 30.75m;
        char c = 'A';
        bool isTrue = true;

        string numToString = 42.ToString();
        double strToDouble = Convert.ToDouble("3.14");

        Console.WriteLine($"byte: {b}");
        Console.WriteLine($"short: {s}");
        Console.WriteLine($"int: {i}");
        Console.WriteLine($"long: {l}");
        Console.WriteLine($"float: {f}");
        Console.WriteLine($"double: {d}");
        Console.WriteLine($"decimal: {dec}");
        Console.WriteLine($"char: {c}");
        Console.WriteLine($"bool: {isTrue}");
        Console.WriteLine($"Converted int to string: {numToString}");
        Console.WriteLine($"Converted string to double: {strToDouble}");


        //Task 4
        int[] favNumbers = { 5, 9, 2, 7, 3 };

        Array.Sort(favNumbers);
        Array.Reverse(favNumbers);

        Console.WriteLine("Sorted and Reversed Numbers:");
        for (int j = 0; j < favNumbers.Length; j++)   // ✅ changed i → j
        {
            Console.WriteLine(favNumbers[j]);
        }

        int position = Array.IndexOf(favNumbers, 7);
        Console.WriteLine($"\nPosition of 7: {position}");


        //Task 5
        DateTime birthDate = new DateTime(2003, 5, 10);
        DateTime currentDate = DateTime.Now;

        TimeSpan ageSpan = currentDate - birthDate;
        int ageInYears = (int)(ageSpan.Days / 365.25);
        

        Console.WriteLine($"Birthdate: {birthDate.ToShortDateString()}");
        Console.WriteLine($"Current Date: {currentDate.ToShortDateString()}");
        Console.WriteLine($"Age: {ageInYears} years");

        DateTime newDate = birthDate.AddDays(10);
        Console.WriteLine($"Birthdate + 10 days: {newDate.ToShortDateString()}");


        //Task 6
        List<string> fruits = new List<string> { "Apple", "Banana", "Mango" };
        fruits.Add("Orange");
        fruits.Remove("Banana");

        Console.WriteLine("Fruits in the list:");
        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }

        Dictionary<int, string> fruitDict = new Dictionary<int, string>
        {
            { 1, "Apple" },
            { 2, "Mango" },
            { 3, "Orange" }
        };

        fruitDict.Add(4, "Grapes");

        Console.WriteLine("\nFruits in the dictionary:");
        foreach (var pair in fruitDict)
        {
            Console.WriteLine($"ID: {pair.Key}, Name: {pair.Value}");
        }
    }
}
