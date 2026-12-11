using System;

abstract class PaymentProcessor
{
    protected double Amount { get; set; }

    public PaymentProcessor(double amount)
    {
        Amount = amount;
    }

    public abstract void ProcessPayment();

    public void PrintReceipt()
    {
        Console.WriteLine("Payment Amount: Rs." + Amount);
        Console.WriteLine("Receipt Generated Successfully");
    }
}
