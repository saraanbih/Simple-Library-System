namespace OOP_Project
{
    class Program
    {
        static void Main(string[] args)
        {
            Admin admin = new Admin("Sara", "sara@library.com");
            Logger.Log($"{admin.FullName} (Admin) created.");

            Book book1 = new Book("C# Programming", "John Doe", 3);
            Book book2 = new Book("OOP Principles", "Jane Smith", 2);

            admin.AddBook(book1);
            admin.AddBook(book2);
            Logger.Log("Books added to library.");

            Console.WriteLine("\n--- All Library Books ---");
            admin.DisplayAllBooks();

            Member member = new Member("Ali", "ali@student.com");
            Logger.Log($"{member.FullName} (Member) joined the library.");

            member.BorrowBook(book1);
            Logger.Log($"{member.FullName} borrowed {book1.Title}");

            Console.WriteLine("\n--- Borrowed Books by Member ---");
            foreach (var b in member.BorrowedBooks)
                Console.WriteLine(b);

            member.ReturnBook(book1);
            Logger.Log($"{member.FullName} returned {book1.Title}");

            Console.WriteLine("\n--- All Library Books (After Return) ---");
            admin.DisplayAllBooks();

            Console.ReadKey();
        }
    }
}
