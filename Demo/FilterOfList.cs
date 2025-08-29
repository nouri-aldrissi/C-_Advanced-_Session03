using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal static class FilterOfList
    {
        public static bool CheckOdd(int num)   
        {
            return num % 2 == 1;
        }

        public static bool CheckEven(int num)  
        {
            return num % 2 == 0;
        }

        public static bool Divisible7(int num)
        {
            return num % 7 == 0;
        }
        public static bool Divisible10(int num)
        {
            return num % 10 == 0;
        }
        public static bool CheckLengthLessThanFour(string name)
        { 
            return name?.Length < 4;
        }
        public static bool CheckLengthMoreThanFour(string name)
        {
            return name?.Length > 4;
        }

    }
}
