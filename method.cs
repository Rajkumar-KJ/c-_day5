using System;

class Methods
{
    static int Add(int a, int b)
    {
        return a + b;
        
    }

    static string Message(string msg)
    {
       return msg;
    }

    public static void Method_class()
    {
       
        Console.WriteLine("Sum: " + Add(5, 10));
        Console.WriteLine("Message: " + Message("Hello, World!"));
    }
}
