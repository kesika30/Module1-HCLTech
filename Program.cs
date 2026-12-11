
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<PaymentProcessor> payments = new List<PaymentProcessor>();

        payments.Add(new CreditCardProcessor(5000));
        payments.Add(new PayPalProcessor(3000));

        foreach (PaymentProcessor payment in payments)
        {
            payment.ProcessPayment();
            payment.PrintReceipt();

            Console.WriteLine("-----------------------------");
        }
    }
}
