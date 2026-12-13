using System;
using System.Collections.Generic;

namespace ConsoleApplication1
{
    class Library
    {
        List<Book> _allBooks = new List<Book>();

        public void AddBook(Book book)
        {
            _allBooks.Add(book);
        }

        public Book FindBookInLibrary(string title)
        {
            return _allBooks.Find( b => string.Equals(b.Title, title, StringComparison.OrdinalIgnoreCase));
        }

        public string BookInformation()
        {
            string bookCollection = "";
            foreach (Book book in _allBooks)
            {
                bookCollection += $"{book.Title} by {book.Author} released {book.Year} available to borrow {book.IsAvailable}\n";
            }
            
            return bookCollection; 
        }
    }
}