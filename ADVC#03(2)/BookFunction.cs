using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADVC_03_2_
{
    public class BookFunction
    {
        public static void GetTitle(Book b) =>Console.WriteLine($"Title: {b.Title}");

        public static void GetAuthor(Book b) =>Console.WriteLine($"Author: {b.Author}");

        public static void GetISBN(Book b) => Console.WriteLine($"ISBN: {b.ISBN}");

        public static void GetPublicationDate(Book b) => Console.WriteLine($"Publication Date: {b.PublicationDate.ToShortDateString()}");
    }
}
