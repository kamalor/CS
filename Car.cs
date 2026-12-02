using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryModule
{
    internal class Car : Transport
    {
        public override double CalcCost(Order order)
        {
            double distance = order.Distance;
            double weight = order.Weight;
            double cost = 50 + 8 * distance + weight; 
            return cost;
        }
        public Car() : base(200) {}
    }
}
