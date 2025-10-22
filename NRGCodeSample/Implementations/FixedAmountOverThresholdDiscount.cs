using NRGCodeSample.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NRGCodeSample.Implementations
{
    /// <summary>
    /// Represents a fixed amount discount applied to items exceeding a certain price threshold.
    /// </summary>
    public class FixedAmountOverThresholdDiscount : IDiscountStrategy
    {
        private readonly decimal _threshold;
        private readonly decimal _discount;
        /// <summary>
        /// Gets the display name of the discount.
        /// </summary>
        public string Name => $"${_discount} off each item over ${_threshold}";

        /// <summary>
        /// Initializes a new instance of <see cref="FixedAmountOverThresholdDiscount"/>.
        /// </summary>
        /// <param name="threshold">The minimum item price to qualify for the discount.</param>
        /// <param name="discount">The fixed discount amount per qualifying item.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when <paramref name="threshold"/> or <paramref name="discount"/> is negative.
        /// </exception>
        public FixedAmountOverThresholdDiscount(decimal threshold, decimal discount)
        {
            if (threshold < 0) 
                throw new ArgumentOutOfRangeException(nameof(threshold), "Threshold cannot be negative.");
            if (discount < 0) 
                throw new ArgumentOutOfRangeException(nameof(discount), "Discount cannot be negative.");

            _threshold = threshold;
            _discount = discount;
        }

        /// <summary>
        /// Applies the fixed discount to items that exceed the threshold.
        /// </summary>
        /// <param name="order">The order to apply the discount to.</param>
        /// <param name="currentTotal">The current total before applying the discount.</param>
        /// <returns>The new total after applying the fixed amount discount.</returns>
        public decimal ApplyDiscount(Order order, decimal currentTotal)
        {
            var totalDiscount = order.Items
                .Where(i => i.Price > _threshold)
                .Sum(i => _discount * i.Quantity);
            return currentTotal - totalDiscount;
        }
    }
}
