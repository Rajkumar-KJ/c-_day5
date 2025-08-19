using System;

class  Recursion_class
{
    static int Factorial(int n)
    {
        if( n == 0)
            return 1;

        return n * Factorial(n - 1);
        
    }

    public static void Recursion_demo()
    {
        Console.WriteLine(Factorial(6));
    }
    
}