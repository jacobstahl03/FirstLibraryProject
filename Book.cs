namespace ConsoleApplication1
{ 
    class Book
    { 
        public string Title { get; }
        public string Author { get; }
        public int Year { get; }
        public bool IsAvailable { get; set; } = true;
        
        public Book(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
        }
    }
}