using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedInterface
{
    internal class PayPalPayment : IPayment
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Paid {amount} using Pay Pal.");
        }

        public bool Refund(decimal amount)
        {
            Console.WriteLine($"Refunded {amount} to Pay Pal.");
            return true;
        }
    }
}
