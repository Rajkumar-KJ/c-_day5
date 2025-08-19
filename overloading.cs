using System;

class Overloading_class
{
    static int Add(int a, int b)
    {
        return a + b;
    }
    
    static double Add(double a , double b)
    {
               return a + b;
    }

    static string Add(string a, string b)
    {
        return a + b;
    }

    public static void Overloading_demo()
    {
        Console.WriteLine("Integer Addition: " + Add(5, 10));
        Console.WriteLine("Double Addition: " + Add(5.5, 10.5));
        Console.WriteLine("String Concatenation: " + Add("Hello, ", "World!"));
    }
}
