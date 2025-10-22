using NRGCodeSample.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NRGCodeSample.Implementations
{
    /// <summary>
    /// Represents a percentage-based discount applied to the total order amount.
    /// </summary>
    public class PercentageDiscount : IDiscountStrategy
    {
        private readonly decimal _percentage;
        public string Name => $"{_percentage:P0} off total";

        /// <summary>
        /// Initializes a new instance of <see cref="PercentageDiscount"/>.
        /// </summary>
        /// <param name="percentage">The discount percentage (0 to 1).</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when <paramref name="percentage"/> is less than 0 or greater than 1.
        /// </exception>
        public PercentageDiscount(decimal percentage)
        {
            if (percentage < 0 || percentage > 1)
                throw new ArgumentOutOfRangeException(nameof(percentage), "Percentage must be between 0 and 1.");

            _percentage = percentage;
        }

        /// <summary>
        /// Applies the percentage discount to the order total.
        /// </summary>
        /// <param name="order">The order to apply the discount to.</param>
        /// <param name="currentTotal">The current total before applying the discount.</param>
        /// <returns>The new total after applying the percentage discount.</returns>
        public decimal ApplyDiscount(Order order, decimal currentTotal)
        {
            if (!order.Items.Any())
                return currentTotal;

            return currentTotal - (currentTotal * _percentage);
        }
    }
}
