using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal static class TestBuiltinDelegate
    {

        public static bool CheckPostive(int num) => num > 0;
        public static string Casting(int num) => num.ToString();
        public static void Print() => Console.WriteLine("Hello From Action Delegate");
        public static void Print(string name) => Console.WriteLine($"Hello {name}");

    }
}
