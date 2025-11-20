namespace task3;

class Program
{
    static void Main(string[] args)
    {
        ParameterDemo demo = new ParameterDemo();
        int intNumber = 5;
        demo.Increase(ref intNumber);
        Console.WriteLine("After Increase method, the value of number: " + intNumber);
        string fullName;
        demo.GetFullName(out fullName);
        Console.WriteLine("Full Name from GetFullName method: " + fullName);
        int sum = demo.SumAll(1, 2, 3, 4, 5);
        Console.WriteLine("Sum from SumAll method: " + sum);
    }
}
