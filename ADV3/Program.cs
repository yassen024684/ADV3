using System;
using System.Collections.Generic;

namespace ADV3
{
    public class Book
    {
        public string ISBN {get; set; }
        public string Title { get; set; }
        public string[] Writers { get; set;}
        public DateTime PubDate { get; set; }
        public decimal Cost { get; set;}

        public Book(string id, string name, string[] authors, DateTime date, decimal price )
        {
            ISBN = id;
            Title = name;
            Writers = authors;
            PubDate = date;
            Cost = price;
        }

        public override string ToString( )
        {
            return $"{Title} - {Cost}$" ;
        }
    }

    public class BookFunctions
    {
        public static string GetBookTitle(Book bk)=>bk.Title ;
        public static string GetBookAuthors(Book bk)=> bk.Writers[0] ;
        public static string GetBookPrice(Book bk)=> bk.Cost.ToString() ;
    }

    public class LibraryEngine
    {
        public static void ProcessBooks(List<Book> booksList,Func<Book, string> funcPtr)
        {
            foreach (Book bookItem in booksList)
                Console.WriteLine(funcPtr(bookItem)) ;
        }
    }
    class Program
    {
        public delegate string BookDelegate(Book bk ) ;

        static void Main()
        {
            List<Book> myBooks = new List<Book>
            {
                new Book("111", "C# Basics", new string[]{"Ali"}, new DateTime(2020,1,1), 150),
                new Book("222", "OOP Concepts", new string[]{"Sara", "Omar"}, new DateTime(2021,5,10), 200)
            };

            BookDelegate ptr1 = BookFunctions.GetBookTitle ;
            Console.WriteLine(" defined delegate ") ;
            LibraryEngine.ProcessBooks(myBooks, new Func<Book, string>(ptr1)) ;

            Console.WriteLine("\n BCL");
            Func<Book, string> ptr2 = BookFunctions.GetBookAuthors;
            LibraryEngine.ProcessBooks(myBooks, ptr2) ;

            Console.WriteLine("\n anonymous method ");
            Func<Book, string> ptr3 = delegate (Book bk) { return bk.ISBN; } ;
            LibraryEngine.ProcessBooks(myBooks, ptr3);

            Console.WriteLine("\n lambda expression ") ;
            Func<Book, string> ptr4 = bk => bk.PubDate.ToShortDateString() ;
            LibraryEngine.ProcessBooks(myBooks, ptr4) ;
        }
    }
}

