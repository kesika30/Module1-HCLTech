
using System;
using System.Collections.Generic;

abstract class PaymentProcessor
{
    protected decimal Amount { get; set; }
    public PaymentProcessor(decimal amount)
    {
        Amount = amount;
    }
    public abstract void ProcessPayment();
    public void PrintReceipt()
    {
        Console.WriteLine("Payment completed successfully.");
        Console.WriteLine("Amount: Rs." + Amount);
    }
}
class CreditCardProcessor : PaymentProcessor
{
    public CreditCardProcessor(decimal amount) : base(amount)
    {
    }
    public override void ProcessPayment()
    {
        Console.WriteLine("Validating credit card...");
        Console.WriteLine("Credit card authorization successful.");
    }
}
class PayPalProcessor : PaymentProcessor
{
    public PayPalProcessor(decimal amount) : base(amount)
    {
    }
    public override void ProcessPayment()
    {
        Console.WriteLine("Checking PayPal login...");
        Console.WriteLine("PayPal account verified successfully.");
    }
}
class Program
{
    static void Main()
    {
        List<PaymentProcessor> payments = new List<PaymentProcessor>();
        payments.Add(new CreditCardProcessor(2500));
        payments.Add(new PayPalProcessor(1500));
        foreach (PaymentProcessor p in payments)
        {
            p.ProcessPayment();
            p.PrintReceipt();
            Console.WriteLine("----------------------");
        }
    }
}
