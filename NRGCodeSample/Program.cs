using NRGCodeSample.Implementations;
using NRGCodeSample.Interfaces;
using NRGCodeSample.Services;


var order = new Order();
order.AddItem(new OrderItem("Laptop", 1000m, 1));
order.AddItem(new OrderItem("Mouse", 25m, 3));

var discounts = new List<IDiscountStrategy>
            {
                new PercentageDiscount(0.10m),
                new FixedAmountOverThresholdDiscount(50m, 5m),
                new BogoDiscount()
            };

var processor = new OrderProcessor(discounts);
processor.PrintSummary(order);
Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();
