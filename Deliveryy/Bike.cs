

namespace Deliveryy.Delivery
{
    internal class Bike : Delivery
    {
        public Bike(double cost, double distance) : base(cost, distance)
        {
        }

        public override double CalculateCost()
        {
            
            return TotalCost;
        }
    }
}
