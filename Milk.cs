namespace CoffeeOrderingSystem
{
    public class Milk : CoffeeDecorator
    {
        public Milk(ICoffee coffee) : base(coffee) { }

        public override string GetDescription()
        {
            return base.GetDescription() + ", Mleko";
        }

        public override double GetCost()
        {
            return base.GetCost() + 1.50;
        }
    }
}