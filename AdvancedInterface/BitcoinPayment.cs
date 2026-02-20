using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedInterface
{
    // Bitcoin Payment
    public class BitcoinPayment : IPayment
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Paid {amount} using Bitcoin.");
        }

        public bool Refund(decimal amount)
        {
            Console.WriteLine($"Refund not possible for Bitcoin.");
            return false;
        }
    }
}
