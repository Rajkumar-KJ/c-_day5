using System;

class Reference
{
    static void Square(ref int num)
    {
               num *= num;
    }

    public static void Ref_demo()
    {
        int number = 5;
        Console.WriteLine("Before Square: " + number);
        Square(ref number);
        Console.WriteLine("After Square: " + number);
    }
}

class Reference2
{
    static void Withdraw(ref double balance ,ref double amount)
    {
        if (amount <= balance)
        {
            balance -= amount;
            Console.WriteLine("Withdrawal successful. New balance: " + balance);
        }
        else
        {
            Console.WriteLine("Insufficient balance");
        }
    }

    public static void Ref_demo2()
    {
        double accbalance = 1000;
        double amountToWithdraw = 200;
        Withdraw(ref accbalance, ref amountToWithdraw);
        Console.WriteLine("Balance after withdrawal: " + accbalance);
    }
}