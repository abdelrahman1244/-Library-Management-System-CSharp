using System;
using System.Collections.Generic;
using System.Text;

namespace __Library_Management_System
{
    internal class Book
    {
        public int Id { get; set; }
        public String Title { get; set; }
        public String Author { get; set; }
        public int Year { get; set; }
        public BookStatus Status { get; set; }
        public enum BookStatus
        {
            Available,
            Borrowed
        }
        public Book(int ID , String Title , String Author , int Year   )
        {
            this.Id = ID;
            this.Title = Title;
            this.Author = Author;
            this.Year = Year;

            Status = BookStatus.Available;

        }

    }
}
