using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    public delegate T BookDelegate<T>(Book book);
    internal class LibraryEngine
    {
        public static void ProcessBooks<T>(List<Book> bList, BookDelegate<T> fptr)
        {
            foreach (Book B in bList)
                Console.WriteLine(fptr(B));

        }
    }
}
