using PaymentApp.Factory;
using PaymentApp.Interfaces;

Console.WriteLine("Enter payment type (paystack/paypal):");
string type = Console.ReadLine();

Console.WriteLine("Enter amount:");
decimal amount = decimal.Parse(Console.ReadLine());

IPaymentProcessor payment = PaymentFactory.Create(type);

payment.Pay(amount);
