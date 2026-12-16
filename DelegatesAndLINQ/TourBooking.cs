namespace DelegatesAndLINQ
{
    public class TourBooking
    {
        // TODO 1: properties CustomerName, Destination, Price, DurationInDay, IsInternational
        public string CustomerName {get; set;} = "";
        public string Destination {get; set;} = "";
        public double Price {get; set;}
        public int DurationInDay {get; set;}
        public bool IsInternational {get; set;}
        // TODO 2: constructor taking all five values
        public TourBooking(string customerName, string destination, double price, int durationInDay, bool isInternational)
        {
            CustomerName = customerName;
            Destination = destination;
            Price = price;
            DurationInDay = durationInDay;
            IsInternational = isInternational;
        }
    }
}