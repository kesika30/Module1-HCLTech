using System;

class PayPalProcessor : PaymentProcessor
{
    public PayPalProcessor(double amount) : base(amount)
    {
    }

    public override void ProcessPayment()
    {
        Console.WriteLine("Processing PayPal Payment...");
        Console.WriteLine("PayPal Login Verified Successfully");
    }
}