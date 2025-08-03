using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADVC_03_2_
{
    public class Book
    {
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public DateTime PublicationDate { get; set; }
        public double Price { get; set; }

        public Book() { }

        public Book(string isbn, string title, string author, DateTime pubDate, double price)
        {
            ISBN = isbn;
            Title = title;
            Author = author;
            PublicationDate = pubDate;
            Price = price;
        }
    }
}
