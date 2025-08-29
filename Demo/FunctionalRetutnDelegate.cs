using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal static class FunctionalRetutnDelegate
    {

        public static Action DelegateAction()
            {
            return delegate () { Console.WriteLine("hiiiii nouri"); } ;
        }

        public static Predicate<int > DelegatePredicate()
        {
            return delegate (int x) { return x >  0; };
        }

        public static Func<char[], string> DelegateFunc()
        {
            return  c =>   new string(c); ;

        }
    }
}
