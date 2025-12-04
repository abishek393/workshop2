namespace Week6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Task 1 
            Rectangle rect = new Rectangle();
            rect.Length = 6;
            rect.Breadth = 7;

            Console.WriteLine($"The details of rectange are + {rect.ShowDetails()}");
            Console.WriteLine($"The area of rectangle is {rect.GetArea()}");
            Console.WriteLine($"The peremiter of rectange is {rect.GetPreimeter()}");


            //Task 2
            Calculate calcAdd = Calculator.Add;
            Calculate calcSubtract = Calculator.Subtract;
            Console.WriteLine("Sum: " + calcAdd(10, 5));
            Console.WriteLine("Difference: " + calcSubtract(10, 5));

            DiscountCalculator dis1 = new DiscountCalculator();


            Console.WriteLine($"This is no discount and the price is {dis1.CalculateFinalPrice(200, dis1.NoDiscount)}");


            Console.WriteLine($"This is seasonal discount and the price is {dis1.CalculateFinalPrice(200, dis1.SeasonalDiscount)}");

            Console.WriteLine($"This is festival discount and the price is {dis1.CalculateFinalPrice(200, dis1.FestivalDiscount)}");

            Console.WriteLine($"This is festival discount and the price is {dis1.CalculateFinalPrice(200, dis1.FestivalDiscount)}");


            Console.WriteLine($"This is lambda value discount and the price is {dis1.CalculateFinalPrice(200, price => price * 0.7)}");

            //Task 3
            int[] numbers = { 3, 8, 12, 5, 20, 7, 1, 18 };
            NumberProcessor processor = new NumberProcessor();

            Console.Write("Even numbers: ");
            processor.ProcessNumbers(numbers, n => n % 2 == 0);

            Console.Write("Numbers greater than 10: ");
            processor.ProcessNumbers(numbers, n => n > 10);

            //Task 4
            List<int> num = new List<int> { 1, 2, 3, 4, 5 };

            LinqOperations linqOps = new LinqOperations();
            linqOps.SquareNumbers(num);


            List<Book> books = new List<Book>
        {
            new Book("C# Basics", 900),
            new Book("Advanced C#", 1200),
            new Book("LINQ in Depth", 1500),
            new Book("ASP.NET Core", 800),
            new Book("Design Patterns", 1300)
        };


            var premiumBooks = books.Where(b => b.Price > 1000);

            Console.WriteLine("Premium Books (Price > Rs. 1000):");
            foreach (var book in premiumBooks)
            {
                Console.WriteLine($"{book.Title} - Rs. {book.Price}");
            }
            List<Student> students = new List<Student>
        {
            new Student("Rohit"),
            new Student("Abisek"),
            new Student("Sita"),
            new Student("Anil"),
            new Student("Binod"),
            new Student("Manisha"),
            new Student("Kiran"),
            new Student("Dipesh"),
            new Student("Pooja"),
            new Student("Sanjay")
        };

            // Sort alphabetically by Name using LINQ
            var sortedStudents = students.OrderBy(s => s.Name);

            Console.WriteLine("Students eligible for AAA scholarship (sorted alphabetically):");
            foreach (var student in sortedStudents)
            {
                Console.WriteLine(student.Name);
            }



            //Task 5
            List<CashierSales> salesList = new List<CashierSales>
        {
            new CashierSales("Rita", 5000),
            new CashierSales("Sita", 7500),
            new CashierSales("Ram", 6200),
            new CashierSales("Shyam", 8100)
        };

            int totalCashiers = salesList.Count();
            double totalSales = salesList.Sum(s => s.Sales);
            double highestSales = salesList.Max(s => s.Sales);
            double lowestSales = salesList.Min(s => s.Sales);
            double averageSales = salesList.Average(s => s.Sales);

            Console.WriteLine($"Total Cashiers: {totalCashiers}");
            Console.WriteLine($"Total Sales: {totalSales}");
            Console.WriteLine($"Highest Sales: {highestSales}");
            Console.WriteLine($"Lowest Sales: {lowestSales}");
            Console.WriteLine($"Average Sales: {averageSales}");


            List<Applicant> applicants = new List<Applicant>
        {
            new Applicant("Ramesh", 20),
            new Applicant("Sita", 17),
            new Applicant("Kiran", 16),
            new Applicant("Anil", 18)
        };


            bool anyUnder18 = applicants.Any(a => a.Age < 18);

            bool allAbove16 = applicants.All(a => a.Age > 16);

            Console.WriteLine($"Any applicant under 18? {anyUnder18}");
            Console.WriteLine($"All applicants above 16? {allAbove16}");



             List<Music> songs = new List<Music>
        {
            new Music("Song A", 180),  
            new Music("Song B", 240),   
            new Music("Song C", 300),   
            new Music("Song D", 650)    
        };

    
        var firstSong = songs.First();
        var lastSong = songs.Last();

     
        var firstAbove4Min = songs.First(s => s.DurationInSeconds > 240);

       
        var firstAbove10Min = songs.FirstOrDefault(s => s.DurationInSeconds > 600);

        Console.WriteLine($"First song: {firstSong.SongName}");
        Console.WriteLine($"Last song: {lastSong.SongName}");
        Console.WriteLine($"First song above 4 minutes: {firstAbove4Min.SongName}");
        Console.WriteLine($"First song above 10 minutes: {(firstAbove10Min != null ? firstAbove10Min.SongName : "None")}");

        }


    }
}