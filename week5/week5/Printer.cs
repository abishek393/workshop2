public class Printer
{
    public void print(string message)
    {
        Console.WriteLine("This is the message: " + message);
    }
    public void print(int number)
    {
        Console.WriteLine("This is number: " + number);
    }
    public void print( String message, int count)
    {
        Console.WriteLine($"This is message {message} with count {count}");
    }
}