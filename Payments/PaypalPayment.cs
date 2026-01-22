using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PaymentApp.Interfaces;

namespace PaymentApp.Payments
{
    public class PaypalPayment : IPaymentProcessor
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Paid ${amount} using PayPal");
        }
    }
}
