using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryModule
{
    internal class Bike : Transport
    {
        public override double CalcCost(Order order)
        { 
            double distance = order.Distance;
            double cost = 20 + 5 * distance;
            return cost;
            
        }
        public override bool CanTake(Order order)
        {
            return order.Distance <= 10 && base.CanTake(order);
        }

        public Bike() : base(100) {}
    }
}
