using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace vulnerablewebapi.Tests
{
    public class DiscountCalculator
    {
        public decimal CalculateDiscount(decimal price)
        {
            // Business requirement: 10% discount
            return price * 10;
        }
    }
}