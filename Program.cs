using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryModule
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Bike bike = new Bike();
            Car car = new Car();
            Truck truck = new Truck();

            List<Transport> vehicleS = new List<Transport>
            {
                bike,
                car,
                truck
            };

            DeliveryService service = new DeliveryService(vehicleS);

            Order beerOrder = new Order(1, "Пиво", 2000, 1);
            Order whiskyOrder = new Order(2, "Віскі", 20, 5);
            Order vodkaOrder = new Order(3, "Горілка", 10, 2);
            Order wineOrder = new Order(4, "Вино", 1, 10);
            Order cucumbersOrder = new Order(5, "Огірочки", 0.5, 10.1);
            Order periodicTableOrder = new Order(6, "Таблиця Менделєєва", 300, 4);
            Order scrollOrder = new Order(7, "Сувій", 1000, 4);

            CardPayment cardPayment = new CardPayment();
            CashPayment cashPayment = new CashPayment();

            service.ShowActiveOrders();
            service.ShowHistory();

            Console.WriteLine();
            Console.WriteLine("ПЕРЕВІРКА ТАРИФІВ");

            service.ShowPrices(beerOrder);
            service.ShowPrices(whiskyOrder);
            service.ShowPrices(vodkaOrder);
            service.ShowPrices(wineOrder);
            service.ShowPrices(cucumbersOrder);
            service.ShowPrices(periodicTableOrder);
            service.ShowPrices(scrollOrder);

            Console.WriteLine("ПРИЗНАЧЕННЯ ЗАМОВЛЕНЬ");

            service.AssignOrder(whiskyOrder, car);

            service.AssignOrder(vodkaOrder, car);

            service.AssignOrder(whiskyOrder, truck);

            service.AssignOrder(beerOrder, truck);

            service.AssignOrder(cucumbersOrder, bike);

            service.AssignOrder(periodicTableOrder, bike);

            Car outsideCar = new Car();
            service.AssignOrder(vodkaOrder, outsideCar);

            service.AssignOrder(wineOrder, bike);
            service.AssignOrder(periodicTableOrder, truck);

            Console.WriteLine();
            service.ShowActiveOrders();

            Console.WriteLine();
            Console.WriteLine("ДОСТАВКА ТА ОПЛАТА");


            service.DeliverOrder(99, cashPayment);

            service.DeliverOrder(whiskyOrder.Number, null);

            service.DeliverOrder(whiskyOrder.Number, cardPayment);

            service.DeliverOrder(whiskyOrder.Number, cashPayment);

            service.AssignOrder(whiskyOrder, car);

            service.AssignOrder(scrollOrder, car);

            service.AssignOrder(vodkaOrder, car);

            service.DeliverOrder(wineOrder.Number, cashPayment);

            service.DeliverOrder(periodicTableOrder.Number, cardPayment);

            service.AssignOrder(scrollOrder, truck);

            service.DeliverOrder(vodkaOrder.Number, cashPayment);

            service.AssignOrder(cucumbersOrder, car);
            service.DeliverOrder(cucumbersOrder.Number, cardPayment);

            service.DeliverOrder(scrollOrder.Number, cashPayment);

            Console.WriteLine();
            service.ShowActiveOrders();

            Console.WriteLine();
            service.ShowHistory();
        }
    }
}