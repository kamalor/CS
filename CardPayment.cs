using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryModule
{
    internal class CardPayment : IPayment
    {
        public void Pay(double amount)
        {
            Console.WriteLine($"Оплачено карткою: {amount} грн.");
        }
    }
}
