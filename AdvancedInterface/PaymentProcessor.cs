using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedInterface
{
    internal class PaymentProcessor
    {
        public void ProcessPayment(IPayment paymentMethod, decimal amount)
        {
            paymentMethod.Pay(amount);
        }
        public void ProcessRefund(IPayment paymentMethod, decimal amount)
        {
            bool success = paymentMethod.Refund(amount);
            if (!success)
                Console.WriteLine("Refund failed!");
        }
    }
}
