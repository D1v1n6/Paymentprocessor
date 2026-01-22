using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PaymentApp.Interfaces;
using PaymentApp.Payments;

namespace PaymentApp.Factory
{
    public static class PaymentFactory
    {
        public static IPaymentProcessor Create(string type)
        {
            return type.ToLower() switch
            {
                "paystack" => new PaystackPayment(),
                "paypal" => new PaypalPayment(),
                _ => throw new ArgumentException("Invalid payment type")
            };
        }
    }
}
