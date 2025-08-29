using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{

    internal class BookFunctions
    {
        public static string GetTitle(Book book) => book.Title;

        public static string[] GetAuthors(Book book) => book.Authors;

        public static decimal GetPrice(Book book) => book.Price;
    }
}
