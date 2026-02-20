using AdvancedInterface;
using System.Diagnostics;

PaymentProcessor paymentproces = new PaymentProcessor();

IPayment creditcard = new CreditCardPayment();
IPayment paypal = new PayPalPayment();
IPayment bitcoin = new BitcoinPayment();

Console.WriteLine("\n Payments");
paymentproces.ProcessPayment(creditcard, 1000);  // Credit Card Payment
paymentproces.ProcessPayment(paypal, 500);   // PayPal Payment
paymentproces.ProcessPayment(bitcoin, 10.05m);  // Bitcoin Payment


Console.WriteLine("\n Refunds");
paymentproces.ProcessRefund(creditcard, 1000);  // Credit Card Payment
paymentproces.ProcessRefund(paypal, 500);   // PayPal Payment
paymentproces.ProcessRefund(bitcoin, 10.05m);