using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryModule
{
    internal class Delivery
    {
        private Order order;
        private Transport assignedTransport;
        private double cost;

        public Delivery(Order inOrder, Transport inTransport)
        {
            order = inOrder;
            assignedTransport = inTransport;
            cost = inTransport.CalcCost(inOrder);
        }

        public Order Order
        {
            get
            {
                return order;
            }
        }

        public Transport AssignedTransport
        {
            get
            {
                return assignedTransport;
            }
        }

        public double Cost
        {
            get
            {
                return cost;
            }
        }
    }
}
