public abstract class ElectronicDevice
{
    private string brand;
    private double price;


    public string Brand
    {
        get
        {
            return brand;
        }
        set
        {
            brand = value;
        }
    }

    public double Price
    {
        get
        {
            return price;
        }
        set
        {

            if (value >= 0) // Prevent negative price
                price = value;
            else
                throw new ArgumentException("Price cannot be negative");
        }


    }

    public abstract void ShowInfo();

    public ElectronicDevice(string brand, double price)
    {
        Brand = brand;
        Price = price;
    }
    
}

public class Laptop : ElectronicDevice
{
    public int RamSize { get; set; }

    public Laptop(string brand, double price, int ramSize)
        : base(brand, price)
    {
        RamSize = ramSize;
    }

    public void TurnOnBattery()
    {
        Console.WriteLine($"{Brand} laptop battery is now ON.");
    }

    public override void ShowInfo()
    {
        Console.WriteLine("Laptop Details:");
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Price: ${Price}");
        Console.WriteLine($"RAM: {RamSize} GB");
    }
}

public class Smartphone : ElectronicDevice
{
    public string CameraResolution { get; set; }

    public Smartphone(string brand, double price, string cameraResolution)
        : base(brand, price)
    {
        CameraResolution = cameraResolution;
    }

    public void EnableCamera()
    {
        Console.WriteLine($"{Brand} smartphone camera is now enabled.");
    }

    public override void ShowInfo()
    {
        Console.WriteLine("Smartphone Details:");
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Price: ${Price}");
        Console.WriteLine($"Camera: {CameraResolution}");
    }
}
