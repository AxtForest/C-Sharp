using System;

namespace Odd_Or_Even
{
    class Program
    {
        static void Main(string[] args)
        {


            int n = Convert.ToInt32(Console.ReadLine());
            // Number is our class; we perform the check inside the Number class.
            //Number bizim classımız number classında kontrol ediyoruz 
            if (Number.isOdd(n))
            {
                Console.WriteLine("ODD NUMBER", n);
            }
            else
            {
                Console.WriteLine("EVEN NUMBER", n);
            }



        }
    }
}
