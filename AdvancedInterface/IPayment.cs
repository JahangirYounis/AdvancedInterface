using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedInterface
{
    internal interface IPayment
    {
        void Pay(decimal amount);     // Payment karne ka method
        bool Refund(decimal amount);  // Refund karne ka method
    }
}
