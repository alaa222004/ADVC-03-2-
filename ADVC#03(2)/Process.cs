using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADVC_03_2_
{
    public delegate void BookDelegate(Book b);
    public class Process
    {
        //public static void ProcessBooks(List<Book> books, BookDelegate   operation)
        //{
        //    foreach (var book in books)
        //    {
        //        operation(book);
        //    }
        //}

        public static void ProcessBooks(List<Book> books, Action<Book> operation)
        {
            foreach (var book in books)
            {
                operation(book);
            }
        }
    }
}

