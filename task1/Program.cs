namespace task1;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        Student student1 = new Student();
        Student student2 = new Student();

        student1.name="abishek";
        student1.age=20;
        student1.address="tehrthum";


        student2.name="ayan";
        student2.age=23;
        student2.address="itahari";

        Console.WriteLine("Student 1:");
        Console.WriteLine("Name: " + student1.name);
        Console.WriteLine("Age: " + student1.age);
        Console.WriteLine("Address: " + student1.address);

        Console.WriteLine("Student 2:");
        Console.WriteLine("Name: " + student2.name);
        Console.WriteLine("Age: " + student2.age);
        Console.WriteLine("Address: " + student2.address);

        Console.WriteLine("School Name: " + Student.schoolName);
    }
}
