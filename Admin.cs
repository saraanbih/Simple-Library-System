namespace OOP_Project
{
    public class Admin : UserBase
    {
        public Admin(string Name, string Email) : base(Name, Email)
        {}
        public List<Book> LibraryBooks { get; set; } = new List<Book>();
        public void AddBook(Book book)
        {
            if (LibraryBooks.Any(b => b.Title.Equals(book.Title, StringComparison.OrdinalIgnoreCase) && b.Author.Equals(book.Author, StringComparison.OrdinalIgnoreCase)))
            {
                var existingBook = LibraryBooks.First(b => b.Title.Equals(book.Title, StringComparison.OrdinalIgnoreCase) && b.Author.Equals(book.Author, StringComparison.OrdinalIgnoreCase));
                existingBook.TotalCopies += book.TotalCopies;
                existingBook.AvailableCopies += book.TotalCopies;
            }
            else
            {
                book.AvailableCopies = book.TotalCopies;
                LibraryBooks.Add(book);
            }
        }
        public void RemoveBook(Book book)
        {
            var existingBook = LibraryBooks.FirstOrDefault(b => b.Id == book.Id);
            if (existingBook != null)
            {
                LibraryBooks.Remove(existingBook);
            }
            else
                Console.WriteLine($"The book: {book.Title} by {book.Author} does not exist in the library.");
        }
        public void DisplayAllBooks()
        {
            if (LibraryBooks.Count == 0)
            {
                Console.WriteLine("No books in the library.");
                return;
            }
            foreach (var book in LibraryBooks)
                Console.WriteLine(book);
        }
    }
}
