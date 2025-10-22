using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NRGCodeSample.Interfaces
{
    /// <summary>
    /// Defines a strategy for applying a discount to an order.
    /// </summary>
    public interface IDiscountStrategy
    {
        string Name { get; }
        decimal ApplyDiscount(Order order, decimal currentTotal);
    }
}
