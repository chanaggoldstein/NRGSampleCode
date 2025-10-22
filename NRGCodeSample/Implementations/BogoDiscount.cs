using NRGCodeSample.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NRGCodeSample.Implementations
{
    /// <summary>
    /// Represents a "Buy One Get One Free" discount for applicable items.
    /// </summary>
    public class BogoDiscount : IDiscountStrategy
    {
        /// <summary>
        /// Gets the display name of the discount.
        /// </summary>
        public string Name => "Buy One Get One Free";

        /// <summary>
        /// Applies the BOGO discount to eligible items in the order.
        /// </summary>
        /// <param name="order">The order to apply the discount to.</param>
        /// <param name="currentTotal">The current total before applying the discount.</param>
        /// <returns>The new total after applying the BOGO discount.</returns>
        public decimal ApplyDiscount(Order order, decimal currentTotal)
        {
            if (!order.Items.Any())
                return currentTotal; 

            decimal discountAmount = 0m;

            foreach (var item in order.Items)
            {
                int freeItems = item.Quantity / 2;
                discountAmount += freeItems * item.Price;
            }

            return currentTotal - discountAmount;
        }
    }
}
