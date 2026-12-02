using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryModule
{
    internal class Truck : Transport
    {
        public override double CalcCost(Order order)
        {
            double distance = order.Distance;
            double weight = order.Weight;
            double cost = 200 + 15 * distance + 0.5 * weight;
            return cost;
        }

        public Truck() : base(1000) {}
    }
}
