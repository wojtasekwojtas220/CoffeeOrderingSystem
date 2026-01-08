namespace CoffeeOrderingSystem
{
    public class SimpleCoffee : ICoffee
    {
        public string GetDescription()
        {
            return "Kawa standardowa";
        }

        public double GetCost()
        {
            return 5.00;
        }
    }
}