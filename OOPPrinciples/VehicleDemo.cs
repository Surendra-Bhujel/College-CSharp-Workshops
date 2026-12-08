namespace OOPPrinciples.VehicleDemo
{
    public class Vehicle
    {
        // TODO 1: Brand, Speed
        public string Brand = "";
        public double Speed;

        // TODO 2: Start(), Stop(), DisplayInfo()
        public void Start()
        {
            Console.WriteLine($"{Brand} is starting.");
        }

        public void Stop()
        {
            Console.WriteLine($"{Brand} is stopping.");
        }
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Brand: {Brand}, Speed: {Speed} km/h");
        }
    }

    public class Car : Vehicle
    {
        // TODO 3: unique field Seats; override DisplayInfo()
        public int Seats;
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Seats: {Seats}");
        }
    }

    public class Motorcycle : Vehicle
    {
        // TODO 4: unique field (e.g. HasFairing); override DisplayInfo()
        public bool HasFairing;

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Type: Motorcycle, Fairing: {HasFairing}");
        }
    }
}