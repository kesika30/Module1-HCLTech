using System;

class CreditCardProcessor : PaymentProcessor
{
    public CreditCardProcessor(double amount) : base(amount)
    {
    }

    public override void ProcessPayment()
    {
        Console.WriteLine("Processing Credit Card Payment...");
        Console.WriteLine("Card Authorization Successful");
    }
}