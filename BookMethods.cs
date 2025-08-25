using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Project
{
    public partial class Book
    {
        public Book(string title, string author, int totalCopies)
        {
            Id = Guid.NewGuid();
            Title = title;
            Author = author;
            TotalCopies = totalCopies;
        }

        public Book(Book other)
        {
            Id = Guid.NewGuid();
            Title = other.Title;
            Author = other.Author;
            TotalCopies = other.TotalCopies;
            AvailableCopies = other.AvailableCopies;
        }

        public bool Borrow()
        {
            if(AvailableCopies > 0)
            {
                AvailableCopies--;
                return true;
            }
            return false;
        }

        public void Return() => AvailableCopies++;

        public override string ToString()
        {
            return $"Book : {Title} by {Author}, Available Copies: {AvailableCopies}, Total Copies: {TotalCopies}";
        }
    }
}
