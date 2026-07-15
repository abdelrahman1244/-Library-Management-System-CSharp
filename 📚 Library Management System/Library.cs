using System;
using System.Collections.Generic;

using System.Text;
using static __Library_Management_System.Book;

namespace __Library_Management_System
{
    public class Library
    {
        int count = 0;
        Book[] books = new Book[100];
 
        public void AddBook()
        {
            if (count < books.Length)
            {
                Console.WriteLine("Book Id :");
                
                if(!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("Invalid Book Id");
                    return;
                }
                for (int i = 0; i < count; i++)
                {
                    if (books[i].Id == id)
                    {
                        Console.WriteLine("Book Id Already Exists");
                        return;
                    }
                }
                Console.WriteLine("Title :");
                string title = Console.ReadLine();//Author
                Console.WriteLine("Author :");
                string author = Console.ReadLine();
                Console.WriteLine("Year :");
                if (!int.TryParse(Console.ReadLine(), out int year))
                {
                    Console.WriteLine("Invalid Year");
                    return;
                }

                Book b = new Book(id, title, author, year);
                books[count] = b;
                count++;
                Console.WriteLine("Book Added Successfully");
            }
            else
            {
                Console.WriteLine("Library is Full");
            }

      
        }


        public void Display()
        {
            Console.WriteLine();
            Console.WriteLine("ID    Title    Author    Year    Status");
            Console.WriteLine("-----------------------------------------");
            if(count > 0)
            {
                for (int i = 0; i < count; i++)
                {
                    Console.WriteLine($"{books[i].Id}    {books[i].Title}    {books[i].Author}    {books[i].Year}    {books[i].Status}");

                }
            }
            else
            {
                Console.WriteLine("No Books Found");
            }

        }


        public int Search(int id)
        {

                for(int i =0 ; i < count; i++ )
                {
                    if (books[i].Id ==id )
                    {
                        return i;
                    }
                }
                return -1;

        }

        private void RemoveBook(int index)
        {

            for(int i = index; i < count - 1 ; i++)
            {
                books[i] = books[i + 1];
            }
            books[count - 1] = null;
            count--;
        }
        public void RemoveBook()
        {
            Console.WriteLine("Enter Book ID");
            if(!int.TryParse(Console.ReadLine(),out int id))
            {
                Console.WriteLine("invalid Id");
                return;
            }
            int index = Search(id);
            if (index == -1)
            {
                Console.WriteLine(" Book Not Found ");
            }
            else
            {
                RemoveBook(index);
                Console.WriteLine("Book Removed Successfully");
            }

        }
         
        public void BorrowBook(int id)
        {
            int index = Search(id);

            if(index == -1)
            {
                Console.WriteLine("Book Not Found");
            }

            else
            {
                if(books[index].Status == BookStatus.Borrowed)
                {
                    Console.WriteLine("Book Already Borrowed");
                }
                else
                {
                    books[index].Status = BookStatus.Borrowed;
                    Console.WriteLine("Book Borrowed Successfully");

                }

            }

        }


        public void ReturnBook(int id)
        {
            int index = Search(id);

            if (index == -1)
            {
                Console.WriteLine("Book Not Found");
            }

            else
            {
                if (books[index].Status == BookStatus.Borrowed)
                {
                    books[index].Status = BookStatus.Available;
                    Console.WriteLine("Book Returned  Successfully");
                }
                else
                {
                    Console.WriteLine("Book is Already Available");


                }

            }

        }
    }
}
