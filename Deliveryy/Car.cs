using System;
using System.Collections.Generic;
using System.Text;

namespace Deliveryy.Delivery
{
    internal class Car : Delivery
    {
        public Car(double cost, double distance) : base(cost, distance)
        {
        }
        public override double CalculateCost()
        {
            
            return TotalCost;
        }
    }
}
