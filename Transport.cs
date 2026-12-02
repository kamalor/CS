using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryModule
{
    internal abstract class Transport
    {
        public abstract double CalcCost(Order order);

        private double maxWeight;

        protected Transport(double limWeight)
        {
            maxWeight = limWeight;
        }

        public virtual bool CanTake(Order order)
        {
            return order.Weight <= maxWeight;
        }

        private bool isBusy;

        public bool IsBusy
        {
            get
            {
                return isBusy;
            }
        }
        public void MarkBusy()
        {
            isBusy = true;
        }
        public void MarkFree()
        {
            isBusy = false;
        }
    }
}
