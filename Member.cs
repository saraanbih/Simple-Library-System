namespace OOP_Project
{
    public class Member : UserBase
    {
        public Member(string Name,string Email) : base(Name,Email)
        {
        }
        public List<Book> BorrowedBooks { get; set; } = new List<Book>();
        public void BorrowBook(Book book)
        {
            if (book.Borrow())
                BorrowedBooks.Add(new Book(book));
            else
                Console.WriteLine($"No copies of {book.Title} are available for borrowing.");
        }

        public void ReturnBook(Book book)
        {
            var borrowedBook = BorrowedBooks.FirstOrDefault(b => b.Id == book.Id);
            if (borrowedBook != null)
            {
                book.Return();
                BorrowedBooks.Remove(borrowedBook);
            }
            else
                Console.WriteLine($"This member did not borrow the book: {book.Title}");
        }
    }
}
