namespace OOPPrinciples.AbstractionDemo
{
    public abstract class Vehicle
    {
        // TODO 1: abstract void StartEngine();
        public abstract void StartEngine();
        // TODO 2: abstract void StopEngine();
        public abstract void StopEngine();
        // TODO 3: void Display() => "This is a vehicle"
        public void Display()
        {
            Console.WriteLine("This is a vehicle");
        }
    }

    public class Car : Vehicle
    {
        // TODO 4: implement both abstract methods
        public override void StartEngine()
        {
            Console.WriteLine("Car engine started.");
        }

        public override void StopEngine()
        {
            Console.WriteLine("Car engine stopped.");
        }
    }

    public class Bike : Vehicle
    {
        // TODO 5: implement both abstract methods
        public override void StartEngine()
        {
            Console.WriteLine("Bike engine started.");
        }
        public override void StopEngine()
        {
            Console.WriteLine("Bike engine stopped.");
        }
    }
}