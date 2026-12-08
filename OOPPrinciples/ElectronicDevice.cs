namespace OOPPrinciples
{
    public abstract class ElectronicDevice
    {
        // TODO 1: private fields brand, price (encapsulation)
        private string brand = "";
        private double price;

        // TODO 2: public properties Brand and Price (get; private set or get-only)
        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }
        public double Price
        {
            get { return price; }
            set { price = value; }
        }

        // TODO 3: constructor initializing Brand and Price
        public ElectronicDevice(string brand, double price)
        {
            this.brand = brand;
            this.price = price;
        }

        // TODO 4: abstract void ShowInfo();
        public abstract void ShowInfo();
    }

    public class Smartphone : ElectronicDevice
    {
        public Smartphone(string brand, double price) : base(brand, price)
        {
        }
        public void EnableCamera()
        {
            Console.WriteLine($"{Brand} smartphone camera enabled.");
        }
        public override void ShowInfo()
        {
            Console.WriteLine($"Smartphone Brand: {Brand}, Price: {Price:C}");
        }
    }
    public class Laptop : ElectronicDevice
    {
        public Laptop(string brand, double price) : base(brand, price)
        {
        }
        public void TurnOnBattery()
        {
            Console.WriteLine($"{Brand} laptop battery mode is on.");
        }
        public override void ShowInfo()
        {
            Console.WriteLine($"Laptop Brand: {Brand}, Price: {Price:C}");
        }
    }
    public class ElectronicsStore
    {
        private List<ElectronicDevice> devices = new List<ElectronicDevice>();
        public void AddDevice(ElectronicDevice device)
        {
            devices.Add(device);
            Console.WriteLine($"{device.Brand} added to the store.");
        }
        public void RemoveDevice(ElectronicDevice device)
        {
            if (devices.Remove(device))
            {
                Console.WriteLine($"Removed: {device.Brand}");
            }
            else
            {
                Console.WriteLine($"Device not found: {device.Brand}");
            }
        }
        public void ShowAllDeviceDetails()
        {
            Console.WriteLine("--- All devices ---");
            foreach (ElectronicDevice device in devices)
            {
                device.ShowInfo();

                // Downcast to call child-specific methods
                if (device is Laptop laptop)
                {
                    laptop.TurnOnBattery();
                }
                else if (device is Smartphone phone)
                {
                    phone.EnableCamera();
                }
            }
        }
    }
}