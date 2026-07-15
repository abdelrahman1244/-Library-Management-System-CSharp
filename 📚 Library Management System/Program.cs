namespace __Library_Management_System
{
    public class Program
    {
        static void Main(string[] args)
        {


            Library l = new Library();
            bool check = true;

            while(check)
            {
                Console.WriteLine("=================================");
                Console.WriteLine("   Library Management System");
                Console.WriteLine("=================================");
                Console.WriteLine("1. Add Book");
                Console.WriteLine("2. Remove  Book");
                Console.WriteLine("3. Search  Book");
                Console.WriteLine("4. Display All Book");
                Console.WriteLine("5. Borrow  Book");
                Console.WriteLine("6. Return  Book");
                Console.WriteLine("7. Exit");
                Console.WriteLine();
                Console.WriteLine("Choose:");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid Choice");
                    Console.ReadKey();
                    continue;
                }
                switch (choice)
                {
                    case 1:
                        l.AddBook();
                        break;
                    case 2:
                        l.RemoveBook();
                        break;
                    case 3:
                        Console.Write("Enter Book ID: ");

                        if (int.TryParse(Console.ReadLine(), out int searchId))
                        {
                            int index = l.Search(searchId);

                            if (index == -1)
                                Console.WriteLine("Book Not Found");
                            else
                                Console.WriteLine("Book Found");
                        }
                        else
                        {
                            Console.WriteLine("Invalid ID");
                        }

                        break;

                    case 4:
                        l.Display();
                        break;

                    case 5:
                        Console.Write("Enter Book ID: ");

                        if (int.TryParse(Console.ReadLine(), out int borrowId))
                        {
                            l.BorrowBook(borrowId);
                        }
                        else
                        {
                            Console.WriteLine("Invalid ID");
                        }

                        break;

                    case 6:
                        Console.Write("Enter Book ID: ");

                        if (int.TryParse(Console.ReadLine(), out int returnId))
                        {
                            l.ReturnBook(returnId);
                        }
                        else
                        {
                            Console.WriteLine("Invalid ID");
                        }

                        break;

                    case 7:
                        check = false;
                        Console.WriteLine("Good Bye...");
                        break;

                    default:
                        Console.WriteLine("Invalid Choice");
                        break;



                }
            }



            




        }
    }
}

