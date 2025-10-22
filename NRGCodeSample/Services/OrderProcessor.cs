using NRGCodeSample.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NRGCodeSample.Services
{
    /// <summary>
    /// Processes an order and applies any applicable discounts.
    /// </summary>
    public class OrderProcessor
    {
        private readonly IEnumerable<IDiscountStrategy> _discounts;

        /// <summary>
        /// Initializes a new instance of <see cref="OrderProcessor"/>.
        /// </summary>
        /// <param name="discounts">A list of discount strategies to apply.</param>
        public OrderProcessor(IEnumerable<IDiscountStrategy> discounts)
        {
            _discounts = discounts;
        }

        /// <summary>
        /// Calculates the total cost of the order after applying all discounts.
        /// </summary>
        /// <param name="order">The order to calculate.</param>
        /// <returns>The total after discounts.</returns>
        public decimal CalculateTotal(Order order)
        {
            if (!order.Items.Any())
                return 0m;

            decimal total = order.TotalWithoutDiscount;
            foreach (var discount in _discounts)
                total = discount.ApplyDiscount(order, total);
            return total;
        }

        /// <summary>
        /// Prints a summary of the order to the console, including items, discounts, and totals.
        /// </summary>
        /// <param name="order">The order to summarize.</param>
        public void PrintSummary(Order order)
        {
            Console.WriteLine("Order Summary");
            Console.WriteLine("-------------");
            Console.WriteLine("Items:");
            foreach (var item in order.Items)
                Console.WriteLine($"- {item.Name} x{item.Quantity} @ {item.Price:C}");

            Console.WriteLine("\nDiscounts Applied:");
            foreach (var discount in _discounts)
                Console.WriteLine($"- {discount.Name}");

            Console.WriteLine($"\nTotal before discount: {order.TotalWithoutDiscount:C}");
            Console.WriteLine($"Total after discount:  {CalculateTotal(order):C}");
        }
    }
}
