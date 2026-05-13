
namespace Deliveryy.Delivery
{
    internal abstract  class Delivery : IDeliveryWay
    {
        public double Distance { get; set; }
        public double Cost { get; set; }

        public double TotalCost {
            
            
            get
            {
                 return Cost * Distance;
            }



           
        }
        public Delivery(double cost , double distance)
        {
            Cost = cost;
            Distance = distance;
            
        }


        public abstract double CalculateCost();
    }
}
