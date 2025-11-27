public class Vehicle
{
    public String Brand{get; set;}
    public Decimal Speed{get; set;}

    public void Start()
    {
        Console.WriteLine($"{Brand}THe car is starting");
    }

    public void Stop()
    {
        Console.WriteLine($"{Brand} is stopping...");
    }

    public virtual void DisplayInfo()
    {
       Console.WriteLine($"Brand: {Brand}, Speed: {Speed} km/h");
    }
}

public class Car : Vehicle
{
    public int Seats{get; set;}
    public override void DisplayInfo()
    {
        base.DisplayInfo(); 
        Console.WriteLine($"Seats: {Seats}");

        
    }
}


public class Motorcycle : Vehicle
{
    public String color{get; set;}
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"The color is: {color}");    
    }
}