public class Teacher
{
    public string Name{get; set;}
    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in english");
    }

    private void  SalaryInfo()
    {
        Console.WriteLine("I have salary info");
    }
}

public class NepaliTeacher : Teacher
{
    public override void Teaching()
    {
        Console.WriteLine("Nepali teacher teaches in Nepali");
    }
}

public  class  EnglishTeahcer : Teacher
{
    public void time()
    {
        Console.WriteLine("Hello i am fulltime");
    }
}