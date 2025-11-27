// Task 1

//Declare a variable named userName to store your name and initialize it.


//using System;
//namespace namePrintingApp;

//    class Geeks
//{
//    static void Main(string[]args)
//    {
//        string userName;
//        userName = "Abisek Thapa";

//        Console.WriteLine(userName);
//    }
//}


// Declare a variable named luckyNumber to store an integer and initialize it to your favorite single-digit number


//using System;
//namespace favouriteNumberApp;

//class Hello
//{
//    static void Main(string[] args)
//    {
//        int favNum;
//        favNum = 7;
//        Console.WriteLine("This is my fav num " + favNum);
//    }
//}


//Use string interpolation to print a single line of output to the console that says: "Hello, [userName]! Your lucky number is [luckyNumber] ."


//using System;
//namespace interpolationApp;

//class Hello
//{
//    static void Main(string[] args)
//    {
//        string userName = "Abisek Thapa";
//        int number = 7;

//        Console.WriteLine($"My name is {userName} and my fav number is {number}");

//    }
//}



// Task 2
//using System.Formats.Asn1;

//class Circle
//{

//    static void Main(string[] args)
//    {
//        const double PI = 3.14;
//        int r = 7;
//        //PI = 4;
//        double areaOfCircle = PI * r  * r;
//        double perimeterOfCircle = 2 * PI * r;
//        Console.WriteLine("The area of circle  is " + areaOfCircle);
//        Console.WriteLine("The perimeter of circle is " + perimeterOfCircle);


//    }

//}
        
// Task 3
//using System;

//class Program
//{
//    static void Main(string[] args)
//    {
//        byte byte1 = 130;
//        short short1 = 1000;
//        int int1 = 5000;
//        long long1 = 12345678912L;
//        float float1 = 12.12f;
//        double double1 = 12334.45;
//        decimal decimal1 = 0.25M;
//        char char1 = 'A';
//        bool bool1 = true;
//        string myString = "3.14";

//        string convettedString = int1.ToString();
//        Console.WriteLine($"Converted String: {convettedString} (Type: {convettedString.GetType()})");

//        double myDouble = double.Parse(myString);
//        Console.WriteLine($"Parsed Double: {myDouble} (Type: {myDouble.GetType()})");

//        Console.WriteLine("\n--- Variable Values ---");
//        Console.WriteLine($"Byte Value: {byte1}");
//        Console.WriteLine($"Short Value: {short1}");
//        Console.WriteLine($"Int Value: {int1}");
//        Console.WriteLine($"Long Value: {long1}");
//        Console.WriteLine($"Float Value: {float1}");
//        Console.WriteLine($"Double Value: {double1}");
//        Console.WriteLine($"Decimal Value: {decimal1}");
//        Console.WriteLine($"Char Value: {char1}");
//        Console.WriteLine($"Boolean Value: {bool1}");
//        Console.WriteLine($"String Value: {myString}");
//    }
//}

// Task 4

//using System;

//int[] favNum = { 1, 7, 3, 4, 5 };

//Array.Sort(favNum);
//foreach (int fav in favNum)
//{
//    Console.WriteLine(fav);
//}

//Array.Reverse(favNum);
//foreach(int fav in favNum)
//{
//    Console.WriteLine(fav);
//}


//int mostFav = Array.IndexOf(favNum, 1);
//Console.WriteLine("This is my most favNum " + mostFav);




//Task 4

//using System;
//DateTime birthday = new DateTime(2005,11,21);
//DateTime now = DateTime.Now;
//TimeSpan age = now - birthday;
//int ageInYear =age.Days / 365;
//DateTime newAge = birthday.AddDays(10);

//Console.WriteLine("This is my age " + birthday);
//Console.WriteLine("This is my birthyear " + birthday.Year);
//Console.WriteLine("This is current time "+ now);
//Console.WriteLine("This is current year " + now.Year);
//Console.WriteLine("This is my age " + age);
//Console.WriteLine("This is age in year " + ageInYear);
//Console.WriteLine(newAge);


//Task 6

using System;
using System.Collections.Generic;

namespace FruitCollectionApp
{
    class Program
    {
        static void Main(string[] args)
        {
            List<string> fruits = new List<string> { "Apple", "Mango", "Banana" };

            fruits.Add("Orange");
            fruits.Remove("Mango");

            Console.WriteLine("Fruits in the list:");
            foreach (var fruit in fruits)
            {
                Console.WriteLine(fruit);
            }

            Dictionary<int, string> fruitDictionary = new Dictionary<int, string>
            {
                { 1, "Apple" },
                { 2, "Banana" },
                { 3, "Orange" }
            };

            fruitDictionary.Add(4, "Grapes");

            Console.WriteLine("\nFruits in the dictionary:");
            foreach (var pair in fruitDictionary)
            {
                Console.WriteLine($"ID: {pair.Key}, Fruit: {pair.Value}");
            }
        }
    }
}

}

