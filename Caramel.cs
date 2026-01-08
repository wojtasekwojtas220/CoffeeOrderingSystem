namespace CoffeeOrderingSystem
{
    public class Caramel : CoffeeDecorator
    {
        public Caramel(ICoffee coffee) : base(coffee) { }

        public override string GetDescription()
        {
            return base.GetDescription() + ", Syrop Karmelowy";
        }

        public override double GetCost()
        {
            return base.GetCost() + 2.00;
        }
    }
}