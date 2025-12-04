namespace week5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount b1 = new BankAccount("12345N", 2000);
            Console.WriteLine("THis is account number" + b1.AccountNumber);

            //Task 2
            Car c1 = new Car
            {
                Brand = "Toyota",
                Speed = 180,
                Seats = 5
            };
            Motorcycle m1 = new Motorcycle
            {
                Brand = "Yamaha",
                Speed = 150,
                color = "Black"
            };
            c1.DisplayInfo();
            Console.WriteLine();

            m1.DisplayInfo();


            //Task 3
            Printer p1 = new Printer();
            Printer p2 = new Printer();
            Printer p3 = new Printer();
            p1.print("hi");
            p2.print(7);
            p3.print("hello", 10);


            NepaliTeacher T1 = new NepaliTeacher();
            EnglishTeahcer T2 = new EnglishTeahcer();
            T1.Teaching();
            T2.time();


            //Task 4

            CarClass car = new CarClass();
            car.StartEngine();
            car.StopEngine();
            car.Display();

            BikeClass bike = new BikeClass();
            bike.StartEngine();
            bike.StopEngine();
            bike.Display();


            //Task 5
            ElectronicsStore store = new ElectronicsStore();

            Laptop laptop1 = new Laptop("Dell", 1200, 16);
            Laptop laptop2 = new Laptop("HP", 900, 8);
            Smartphone phone1 = new Smartphone("Samsung", 800, "108MP");
            Smartphone phone2 = new Smartphone("Apple", 1200, "12MP");

            store.AddDevice(laptop1);
            store.AddDevice(laptop2);
            store.AddDevice(phone1);
            store.AddDevice(phone2);

            store.ShowAllDeviceDetails();

        }
    }
}