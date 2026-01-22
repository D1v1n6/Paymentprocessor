using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PaymentApp.Interfaces
{
    public interface IPaymentProcessor
    {
        void Pay(decimal amount);
    }
}