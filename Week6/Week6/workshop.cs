public class Rectangle
{
    private double length;
    private double breadth;

    public double Length
    {
        get => length;
        set => length = value;
    }

    public double Breadth
    {
        get => breadth;
        set => breadth = value;
    }

    public double GetArea() => length * breadth;
    public String ShowDetails() => $"Length: {length}, breadth: {breadth}";

    public double GetPreimeter() => 2 * (length + breadth);
}


//Task 2 

public delegate int Calculate(int age, int number);
public delegate double DiscountStrategy(double price);




public class Calculator
{
    public static int Add(int a, int b) => a + b;
    public static int Subtract(int a, int b) => a - b;
}

public class DiscountCalculator
{
    public double FestivalDiscount(double price) => price - (0.2 * price);
    public double SeasonalDiscount(double price) => price - (0.1 * price);

    public double NoDiscount(double price) => price;

    public double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy) => strategy(originalPrice);
}


// Task 3
public class NumberProcessor
{
    public void ProcessNumbers(int[] numbers, Func<int, bool> condition)
    {
        foreach (int number in numbers)
        {

            if (condition(number))
            {
                Console.Write(number + " ");
            }
        }

    }

}


//Task 4
public class LinqOperations
{
    public void SquareNumbers(List<int> num)
    {
 
        IEnumerable<int> squaredNumbers = num.Select(n => n * n);



        Console.WriteLine("Squared numbers:");
        foreach (int n in squaredNumbers)
        {
            Console.WriteLine(n);
        }
    }
}

public class Book
{
    public string Title { get; set; }
    public double Price { get; set; }

    public Book(string title, double price)
    {
        Title = title;
        Price = price;
    }
}

public class Student
{
    public string Name { get; set; }

    public Student(string name)
    {
        Name = name;
    }
}

//Task 5 
public class CashierSales
{
    public string CashierName { get; set; }
    public double Sales { get; set; }

    public CashierSales(string name, double sales)
    {
        CashierName = name;
        Sales = sales;
    }
}

public class Applicant
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Applicant(string name, int age)
    {
        Name = name;
        Age = age;
    }
}


public class Music
{
    public string SongName { get; set; }
    public int DurationInSeconds { get; set; } 

    public Music(string name, int duration)
    {
        SongName = name;
        DurationInSeconds = duration;
    }
}






