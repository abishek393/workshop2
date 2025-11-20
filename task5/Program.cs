namespace task5;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the Day: ");
        string day = Console.ReadLine();

        DataType dayType;

        if (day.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
            day.Equals("Saturday", StringComparison.OrdinalIgnoreCase))
        {
            dayType = DataType.Weekend;
        }
        else
        {
            dayType = DataType.Weekday;
        }

        Console.WriteLine($"It is: {dayType}.");
        Console.WriteLine();


        Book book1 = new Book("Nepali book", "Laxmi prasad devkota", 2309);


        Book book2 = book1 with { Title = "application development", price = 49.99 };

        Console.WriteLine("Book 1:");
        Console.WriteLine(book1);
        Console.WriteLine();


        var (title, author, price) = book2;

        Console.WriteLine("Book 2:");
        Console.WriteLine($"Title: {title}, Author: {author}, Price: {price}");
    }
}
