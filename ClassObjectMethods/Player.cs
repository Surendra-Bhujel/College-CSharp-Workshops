namespace ClassObjectMethods
{
    public class Player
    {
        // TODO 1: instance fields playerName, level, health
        public string PlayerName = "Unknown";
        public int Level = 1;
        public int Health = 100;

        // TODO 2: default constructor that only prints "Default constructor has been called"
        public Player()
        {
            Console.WriteLine("Default constructor has been called");
        }
        // TODO 3: parameterized constructor setting all three fields
        public Player(string name, int level, int health)
        {
            PlayerName = name;
            Level = level;
            Health = health;
        }
    }
}