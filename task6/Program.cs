namespace task6;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        Console.WriteLine("Enter marks: ");
        bool success1 = int.TryParse(Console.ReadLine(), out int marks);

        Console.WriteLine("Enter total marks: ");
        bool success2 = int.TryParse(Console.ReadLine(), out int totalMarks);

        if (!success1 || !success2)
        {
            Console.WriteLine("Please enter valid numbers.");
            return;
        }

        if (totalMarks == 0)
        {
            Console.WriteLine("Total marks cannot be zero.");
            return;
        }

        // till then we have valid inputs and in debugging the values are like this
        // succeess1 [bool]: true
        // success2 [bool]: true
        // marks [int]: 23
        // totalMarks [int]: 230

        double percentage = marks / totalMarks * 100;
        Console.WriteLine($"Percentage: {percentage}%");

        // the debugging percentage
        // percentage [double]: 0

        // i got the issue here
        // marks and totalMarks are both integers
        // so marks / totalMarks does integer division
        // which results in 0 when marks < totalMarks
        // then 0 * 100 is still 0
        // to fix this we need to do floating point division
        // by casting one of the operands to double
        double fixedPercentage = (double)marks / totalMarks * 100;
        Console.WriteLine($"Fixed Percentage: {fixedPercentage}%");
    }
}
