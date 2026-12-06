using LibraryBookStudio.Models;

namespace LibraryBookStudio.Interfaces
{
    public interface ILibraryOperations
    {
        void AddBook(string title, string author, string genre, bool isAvailable);
        void RegisterMember(string name, string email);
        bool BorrowBook(int bookId, int memberId, int days, out string message);
        bool ReturnBook(int bookId, out string message);
        List<Book> SearchBooks(string searchTerm);
        List<Book> GetBooksByStatus(bool isAvailable);
        List<BorrowRecord> GetOverdueRecords();
    }
}
