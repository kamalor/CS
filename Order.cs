using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryModule
{
    internal class Order
    {
        private int number;
        private string description;
        private double weight;
        private double distance;
        public Order(int inNumber, string inDescription, double inWeight, double inDistance)
        {
            number = inNumber;
            description = inDescription;
            weight = inWeight;
            distance = inDistance;
        }
        public int Number
        {
            get
            {
                return number;
            }

        }

        public string Description
        {
            get
            {
                return description;
            }
        }

        public double Weight
        {
            get
            {
                return weight;
            }

        }

        public double Distance
        {
            get
            {
                return distance;
            }
        }


    }
}
