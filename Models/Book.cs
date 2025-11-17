using System;
using System.ComponentModel.DataAnnotations;


namespace Mihai_NarcisaIlaria_Lab2.Models
{
    public class Book
    {
        public int ID { get; set; }
        public string Title { get; set; } = string.Empty;

        public decimal Price { get; set; }
        public DateTime PublishingDate { get; set; }

        public int PublisherID { get; set; }
        public Publisher? Publisher { get; set; }

        public int AuthorID { get; set; }
        public Author? Author { get; set; }
    }
}
