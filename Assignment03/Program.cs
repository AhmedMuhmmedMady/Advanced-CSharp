namespace Assignment03
{
    // Book Class
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string Publisher { get; set; }
        public string ISBN { get; set; }
        public DateTime PublicationDate { get; set; }

        public override string ToString()
        {
            return "Title: " + Title + ", Author: " + Author + ", Publisher: " + Publisher + ", ISBN: " + ISBN + ", Date: " + PublicationDate.ToShortDateString();
        }
    }

    // BookFunctions Class
    public static class BookFunctions
    {
        public static string GetTitle(Book b)
        {
            return b.Title;
        }

        public static string GetAuthor(Book b)
        {
            return b.Author;
        }

        public static string GetPublisher(Book b)
        {
            return b.Publisher;
        }

        public static string GetISBN(Book b)
        {
            return b.ISBN;
        }

        public static DateTime GetPublicationDate(Book b)
        {
            return b.PublicationDate;
        }
    }

    // LibraryEngine Class
    public class LibraryEngine
    {
        // (a) User-defined delegate
        #region UserDefinedDelegate
        public delegate string BookDelegate(Book b);

        public static void ProcessBooksWithDelegate(List<Book> books, BookDelegate fPtr)
        {
            foreach (Book bk in books)
            {
                Console.WriteLine(fPtr(bk));
            }
        }
        #endregion

        // (b) BCL Delegates
        #region BCLDelegates
        public static void ProcessBooksWithFunc(List<Book> books, Func<Book, string> fPtr)
        {
            foreach (Book bk in books)
            {
                Console.WriteLine(fPtr(bk));
            }
        }
        #endregion

        // (c) Anonymous Method
        #region AnonymousMethod
        public static void ProcessBooksWithISBN(List<Book> books)
        {
            Func<Book, string> fPtr = delegate (Book bk)
            {
                return bk.ISBN;
            };

            foreach (Book bk in books)
            {
                Console.WriteLine(fPtr(bk));
            }
        }
        #endregion

        // (d) Lambda Expression
        #region LambdaExpression
        public static void ProcessBooksWithPublicationDate(List<Book> books)
        {
            Func<Book, DateTime> fPtr = (Book bk) => { return bk.PublicationDate; };

            foreach (Book bk in books)
            {
                Console.WriteLine(fPtr(bk));
            }
        }
        #endregion
    }
    class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>();

            Book b1 = new Book();
            b1.Title = "C#";
            b1.Author = "ahmed ali";
            b1.Publisher = "pearson";
            b1.ISBN = "12345";
            b1.PublicationDate = new DateTime(2019, 1, 1);

            Book b2 = new Book();
            b2.Title = "java";
            b2.Author = "muhmed sais";
            b2.Publisher = "pearson";
            b2.ISBN = "67890";
            b2.PublicationDate = new DateTime(2015, 1, 1);

            books.Add(b1);
            books.Add(b2);

            LibraryEngine.ProcessBooksWithDelegate(books, BookFunctions.GetTitle);
            Console.WriteLine();
            LibraryEngine.ProcessBooksWithFunc(books, BookFunctions.GetAuthor);
            Console.WriteLine();
            LibraryEngine.ProcessBooksWithISBN(books);
            Console.WriteLine();
            LibraryEngine.ProcessBooksWithPublicationDate(books);
        }
    }
}
