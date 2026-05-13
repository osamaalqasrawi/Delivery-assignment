using System;
using System.Collections.Generic;
using System.Text;

namespace Deliveryy.Delivery
{
    internal class Drone : Delivery
    {
        public Drone(double cost, double distance) : base(cost, distance) 
        {
        }

        public override double CalculateCost()
        {
            
            
            return TotalCost ;
        }
    }
}