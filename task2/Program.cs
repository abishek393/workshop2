namespace task2;

class Program
{
    static void Main(string[] args)
    {
        Calculator calculator = new Calculator();
        calculator.PrintWelcome();
        int sum = calculator.Add(5, 40);
        Console.WriteLine("Sum: " + sum);
        int product1 = calculator.Multiply(5, 40);
        Console.WriteLine("Product with two arguments: " + product1);
        int product2 = calculator.Multiply(10);
        Console.WriteLine("Product with one argument: " + product2);
    }
}
