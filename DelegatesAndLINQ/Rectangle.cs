namespace DelegatesAndLINQ
{
    public class Rectangle
    {
        // TODO 1: private double length; private double breadth;
        private double length;
        private double breadth;

        // TODO 2: Length property — get and set as expression bodies
        public double Length
        {
            get => length;
            set => length = value;

        }
        // TODO 3: Breadth property — get and set as expression bodies
        public double Breadth
        {
            get => breadth;
            set => breadth = value;
        }
        // TODO 4: GetArea() => ...
        public double GetArea() => length * breadth;
        
        // TODO 5: GetPerimeter() => ...   (new method: 2 * (length + breadth))
        public double GetPerimeter() => 2 * (length + breadth);
        
        // TODO 6: ShowDetails() => ...
        public string ShowDetails() => $"Length: {length}, Breadth: {breadth}";
       
    }
}