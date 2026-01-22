using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PaymentApp.Interfaces;

namespace PaymentApp.Payments
{
    public class PaystackPayment : IPaymentProcessor
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Paid ₦{amount} using Paystack");
        }
    }
}