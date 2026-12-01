namespace ClassObjectMethods
{
    public class Calculator
    {
        // TODO 1: void PrintWelcome() printing "Welcome to the Calculator"
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to the Calculator");
        }
        // TODO 2: int Add(int num1, int num2) returning the sum
        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }
        // TODO 3: int Multiply(int num1, int num2 = 1) returning the product
        public int Multiply(int num1, int num2 = 1)
        {
            return num1 * num2;
        }
    }
}