using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedInterface
{
    internal class CreditCardPayment : IPayment
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Paid {amount} using Credit Card.");
        }

        public bool Refund(decimal amount)
        {
            Console.WriteLine($"Refunded {amount} to Credit Card.");
            return true;
        }
    }
}
