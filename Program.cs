using System;

namespace ConsoleApplication1
{
    static class Program
    {
        public static void Main(string[] args)
        {
            Library library = new Library();
            Member member = new Member(1, "Jacob");
            bool showingMenu = true;

            while (showingMenu)
            {
                ShowMenu(member, library);
            }
            
        }
        
        static void ShowMenu(Member member, Library library)
        {
            Console.WriteLine(" \n What do you want to do? \n 1. Borrow a book: \n 2. Return a book: " +
                              "\n 3. View existing books:" + " \n 4. Add a new book: \n 5. Exit");
                
            switch (Console.ReadLine())
            {
                case "1":
                    member.BorrowBooks(library);
                    break;
                case "2":
                    member.ReturnBooks(library);
                    break;
                case "3":
                    Console.WriteLine(library.BookInformation());
                    break;
                case "4":
                    Console.WriteLine("What is the book called?");
                    string title =  Console.ReadLine();
                    Console.WriteLine("\nWho is the author of the book?");
                    string author = Console.ReadLine();
                    Console.WriteLine("\nWhat year was the book published");
                    int year;
                    while (!int.TryParse(Console.ReadLine(), out year))
                    {
                        Console.WriteLine("Please enter a valid year: ");
                    }
                    Book book = new Book (title, author, year);
                    library.AddBook(book);
                    Console.WriteLine($"\n{book.Title} has been added to the library");
                    break;
                case "5":
                    Environment.Exit(0);
                    break;
            }

        }
    }
}



   

    