using System;

class Program
{
    static void Main(string[] args)
    {
      Methods.Method_class();
       Reference.Ref_demo();
        Reference2.Ref_demo2();
        Out_class.Out_demo();
        Overloading_class.Overloading_demo();
        Recursion_class.Recursion_demo();

        Payment p1 = new Payment();
        p1.Process();

        Gpay p2 = new Gpay();
        p2.Process();

        Payment p3 = new Paypal();
        p3.Process();



    }
}
