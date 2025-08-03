using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace ADVC_03_2_
{
    internal class Program
    {
        static void Main()
        {
            List<Book> books = new List<Book>
            {
                new Book { ISBN = "111", Title = "C# Basics", Author = "Ali", PublicationDate = new DateTime(2023, 1, 1), Price = 100 },
                new Book { ISBN = "222", Title = "OOP Concepts", Author = "Sara", PublicationDate = new DateTime(2024, 5, 10), Price = 150 }
            };
            Process.ProcessBooks(books, BookFunction.GetTitle);
            Process.ProcessBooks(books, BookFunction.GetAuthor);

            Process.ProcessBooks(books, delegate (Book b)
            {
                Console.WriteLine($"ISBN: {b.ISBN}");
            });

            Process.ProcessBooks(books, b => Console.WriteLine($"Publication Date: {b.PublicationDate.ToShortDateString()}"));

        }
    }
}
