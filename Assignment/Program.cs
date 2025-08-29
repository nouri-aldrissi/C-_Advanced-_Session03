namespace Assignment
{

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>
             {
                new("10", "C# Basics", new[] { "Ali", "al-drissi" }, new DateTime(2025/06/30), 150m),
                new("20", "ASP.NET Core", new[] { "Nouri Ali" },  new DateTime(2025/06/1), 200m)
            };

           
            Console.WriteLine("Delegate => Title");
            BookDelegate<string> titleDelegate = BookFunctions.GetTitle;
            LibraryEngine.ProcessBooks(books, titleDelegate);

            Console.WriteLine("\nDelegate => Authors");
            BookDelegate<string> authorsDelegate = b => string.Join(", ", BookFunctions.GetAuthors(b));
            LibraryEngine.ProcessBooks(books, authorsDelegate);


            Console.WriteLine("\nDelegate => Price ");
            BookDelegate<decimal> priceDelegate = BookFunctions.GetPrice;
            LibraryEngine.ProcessBooks(books, priceDelegate);

            Console.WriteLine("\nAnonymous Method  => ISBN");
            BookDelegate<string> isbnAnon = delegate (Book b) { return b.ISBN; };
            LibraryEngine.ProcessBooks(books, isbnAnon);    
            
            Console.WriteLine("\nLambda Expression => PublicationDate");
            LibraryEngine.ProcessBooks(books, b => b.PublicationDate);

           


        }
    }
}
