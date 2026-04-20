using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session01_EFcore
{
    internal class Book
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string ISBN { get; set; }

        public decimal Price { get; set; }
        public int Pages { get; set; }

        public int PublishedYear { get; set; }
        public bool IsInStock { get; set; }
        //
    }
}
