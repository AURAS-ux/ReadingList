using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReadingList.src.Domain
{
    public class Book
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Author { get; set; }
        public int Year { get; set; }
        public int Pages { get; set; }
        public required string Genre { get; set; }
        public required string Finished { get; set; }
        public float Rating { get; set; }
    }
}
