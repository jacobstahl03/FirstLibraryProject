using System;
using System.Collections.Generic;

namespace ConsoleApplication1
{
    class Member
    {
        public int MemberId { get; }
        public string MemberName { get; }
        
        private List<Book> _borrowedBooks = new List<Book>();

        public Member(int memberId, string memberName)
        {
            MemberId = memberId;
            MemberName = memberName;
        }
        
        public void BorrowBooks(Library library)
        {
            Console.WriteLine("Which book would you like to borrow?");
            Book book = library.FindBookInLibrary(Console.ReadLine());
            if (book == null)
            {
                Console.WriteLine("That book doesnt exist");
            }
            else if (book.IsAvailable)
            {
                _borrowedBooks.Add(book);
                Console.WriteLine($"{book.Title} succesfully borrowed at {DateTime.Now}");
                book.IsAvailable = false;
            }
            else
            {
                Console.WriteLine($"{book.Title} is already borrowed");
            }
            
        }

        public void ReturnBooks(Library library)
        {
            Console.WriteLine("Which book would you like to return?");
            Book book = FindBookByOwner(Console.ReadLine());
            if (book == null) 
                Console.WriteLine("You haven't borrowed that book");
            else 
            {
                _borrowedBooks.Remove(book);
                Console.WriteLine($"{book.Title} successfully returned at {DateTime.Now}");
                book.IsAvailable = true;
            }
            
        }
        
        private Book FindBookByOwner(string title)
        {
            return _borrowedBooks.Find( b => string.Equals(b.Title, title, StringComparison.OrdinalIgnoreCase));
        }
    }
    
}
