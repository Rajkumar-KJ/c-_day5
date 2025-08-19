using System;
class Out_class
{
    static void Divide(int a , int b , out int remainder)
    {
        remainder = a & b;
    }

    public static void Out_demo()
    {
        int rem;
        Divide(10,2,out rem);
        Console.WriteLine(rem);
    }
}