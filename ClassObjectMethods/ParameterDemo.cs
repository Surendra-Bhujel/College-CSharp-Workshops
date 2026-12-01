namespace ClassObjectMethods
{
    public class ParameterDemo
    {
        // TODO 1: void Increase(ref int number) — add 10 to number
        public void Increase(ref int number)
        {
            number += 10;

        }
        // TODO 2: void GetFullName(out string fullname) — assign your full name
        public void GetFullName(out string fullname)
        {
            fullname = "Rohan Mehta";
        }
        // TODO 3: int SumAll(params int[] numbers) — return the total
        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach(int number in numbers)
            {
                sum += number;
                
            }
            return sum;
        }
    }
}