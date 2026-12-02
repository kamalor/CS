using System;
using System.Collections.Generic;

namespace DeliveryModule
{
    internal class DeliveryService
    {
        private List<Transport> vehicleS;
        private List<Delivery> activeDeliveries = new List<Delivery>();
        private List<Delivery> deliveryHistory = new List<Delivery>();

        public DeliveryService(List<Transport> transportList)
        {
            vehicleS = transportList;
        }

        public void ShowPrices(Order order)
        {
            Console.WriteLine($"Замовлення №{order.Number}: {order.Description}");
            Console.WriteLine($"Вага: {order.Weight} кг. Відстань: {order.Distance} км.");

            bool foundTransport = false;

            foreach (Transport vehicle in vehicleS)
            {
                if (vehicle.CanTake(order))
                {
                    Console.WriteLine($"Транспорт: {vehicle.GetType().Name}. Ціна: {vehicle.CalcCost(order)} грн.");
                    foundTransport = true;
                }
            }

            if (!foundTransport)
            {
                Console.WriteLine("Немає транспорту, який може взяти це замовлення.");
            }

            Console.WriteLine();
        }

        public bool AssignOrder(Order order, Transport transport)
        {
            if (!vehicleS.Contains(transport))
            {
                Console.WriteLine("Цей транспорт відсутній у службі.");
                return false;
            }

            foreach (Delivery delivery in activeDeliveries)
            {
                if (delivery.Order.Number == order.Number)
                {
                    Console.WriteLine($"Замовлення №{order.Number} уже призначене.");
                    return false;
                }
            }

            foreach (Delivery delivery in deliveryHistory)
            {
                if (delivery.Order.Number == order.Number)
                {
                    Console.WriteLine($"Замовлення №{order.Number} уже доставлене.");
                    return false;
                }
            }

            if (transport.IsBusy)
            {
                Console.WriteLine($"{transport.GetType().Name} зайнятий.");
                return false;
            }

            if (!transport.CanTake(order))
            {
                Console.WriteLine($"{transport.GetType().Name} не може взяти замовлення №{order.Number}: завелика вага або відстань.");
                return false;
            }

            Delivery newDelivery = new Delivery(order, transport);
            activeDeliveries.Add(newDelivery);
            transport.MarkBusy();

            Console.WriteLine($"Замовлення №{order.Number} призначено на {transport.GetType().Name}. Ціна: {newDelivery.Cost} грн.");

            return true;
        }

        public bool DeliverOrder(int orderNumber, IPayment payment)
        {
            if (payment == null)
            {
                Console.WriteLine("Спосіб оплати не вказано.");
                return false;
            }

            for (int i = 0; i < activeDeliveries.Count; i++)
            {
                Delivery delivery = activeDeliveries[i];

                if (delivery.Order.Number == orderNumber)
                {
                    payment.Pay(delivery.Cost);

                    delivery.AssignedTransport.MarkFree();
                    deliveryHistory.Add(delivery);
                    activeDeliveries.RemoveAt(i);

                    Console.WriteLine($"Замовлення №{orderNumber} доставлене. Транспорт звільнено.");

                    return true;
                }
            }

            Console.WriteLine($"Активне замовлення №{orderNumber} не знайдене.");
            return false;
        }

        public void ShowActiveOrders()
        {
            Console.WriteLine("Активні замовлення:");

            if (activeDeliveries.Count == 0)
            {
                Console.WriteLine("Активних замовлень немає.");
                return;
            }

            foreach (Delivery delivery in activeDeliveries)
            {
                Console.WriteLine($"№{delivery.Order.Number}: {delivery.Order.Description}, {delivery.AssignedTransport.GetType().Name}, {delivery.Cost} грн.");
            }
        }

        public void ShowHistory()
        {
            Console.WriteLine("Історія доставок:");

            if (deliveryHistory.Count == 0)
            {
                Console.WriteLine("Історія доставок порожня");
                return;
            }

            foreach (Delivery delivery in deliveryHistory)
            {
                Console.WriteLine($"№{delivery.Order.Number}: {delivery.Order.Description}, {delivery.AssignedTransport.GetType().Name}, {delivery.Cost} грн.");
            }
        }
    }
}