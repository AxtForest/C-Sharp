using System;
using System.Collections.Generic;
using System.Text;

namespace Odd_Or_Even
{
    public class Number
    {

        public static bool isOdd(int n)
        {
            // Checks whether the given number is odd or even; returns true if odd, false if even.
            //Parametre olarak aldıgı sayinin tek mi yoksa çift mi oldugunu kontrol eder tekse true cift ise false döner
            if (n % 2 == 1)
            {
                return true;
            }
            else
                return false;
        }

    }
}
