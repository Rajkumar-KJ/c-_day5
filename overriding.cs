using System;

class Payment
{
    public virtual void Process()
    {
        Console.WriteLine("Processing payment");
    }
}

class Gpay : Payment
{
    public override void Process()
    {
        Console.WriteLine("Processing GPay payment");
    }
}

class Paypal : Payment
{
    public override void Process()
    {
        Console.WriteLine("Processing PayPal payment");
    }
}


