using LibraryBookStudio.Interfaces;
using LibraryBookStudio.Models;

namespace LibraryBookStudio.Services
{
    public class LibraryManager : ILibraryOperations
    {
        // Dynamic collections (Lists) to store objects
        private List<Book> _books = new List<Book>();
        private List<Member> _members = new List<Member>();
        private List<BorrowRecord> _borrowRecords = new List<BorrowRecord>();

        // Fixed-size Array for standard library genres
        private readonly string[] _supportedGenres = new string[]
        {
            "Programming", "Fiction", "Sci-Fi", "History", "Biography", "Science"
        };

        private int _bookIdCounter = 1;
        private int _memberIdCounter = 1;

        private bool _suspendSave = false;

        public LibraryManager()
        {
            LoadFromJson();
        }

        // Load saved data if the JSON file exists, otherwise seed sample data and create the file
        private void LoadFromJson()
        {
            LibraryData? data = JsonStorage.FileExists() ? JsonStorage.Load() : null;

            if (data == null)
            {
                _suspendSave = true;
                LoadInitialData();
                _suspendSave = false;
                SaveToJson();
                return;
            }

            foreach (BookData b in data.Books)
            {
                _books.Add(new Book(b.Id, b.Title, b.Author, b.Genre, b.IsAvailable));
            }
            foreach (MemberData m in data.Members)
            {
                _members.Add(new Member(m.Id, m.FullName, m.Email));
            }
            foreach (BorrowRecordData r in data.BorrowRecords)
            {
                _borrowRecords.Add(new BorrowRecord(r.BookId, r.MemberId, r.BorrowDate, r.DueDate));
            }
            _bookIdCounter = data.NextBookId;
            _memberIdCounter = data.NextMemberId;
        }

        // Write everything to the JSON file; called after every change
        private void SaveToJson()
        {
            if (_suspendSave) return;

            LibraryData data = new LibraryData
            {
                NextBookId = _bookIdCounter,
                NextMemberId = _memberIdCounter
            };

            foreach (Book b in _books)
            {
                data.Books.Add(new BookData { Id = b.Id, Title = b.Title, Author = b.Author, Genre = b.Genre, IsAvailable = b.IsAvailable });
            }
            foreach (Member m in _members)
            {
                data.Members.Add(new MemberData { Id = m.Id, FullName = m.FullName, Email = m.Email });
            }
            foreach (BorrowRecord r in _borrowRecords)
            {
                data.BorrowRecords.Add(new BorrowRecordData { BookId = r.BookId, MemberId = r.MemberId, BorrowDate = r.BorrowDate, DueDate = r.DueDate });
            }

            JsonStorage.Save(data);
        }

        // Returns the array of predefined genres
        public string[] GetSupportedGenres()
        {
            return _supportedGenres;
        }

        private void LoadInitialData()
        {
            AddBook("Clean Code", "Robert C. Martin", "Programming", true);
            AddBook("Dune", "Frank Herbert", "Sci-Fi", false);
            AddBook("Sapiens", "Yuval Noah Harari", "History", true);

            RegisterMember("Pavan Hegade", "pavan@example.com");
            RegisterMember("Ananya Rao", "ananya@example.com");

            // Add a sample overdue record (borrowed 20 days ago, due 6 days ago)
            BorrowRecord overdueSample = new BorrowRecord(
                bookId: 2,
                memberId: 1,
                borrowDate: DateTime.Now.AddDays(-20),
                dueDate: DateTime.Now.AddDays(-6)
            );
            _borrowRecords.Add(overdueSample);
        }

        public void AddBook(string title, string author, string genre, bool isAvailable)
        {
            Book newBook = new Book(_bookIdCounter, title, author, genre, isAvailable);
            _books.Add(newBook);
            _bookIdCounter++;
            SaveToJson();
        }

        public void RegisterMember(string name, string email)
        {
            Member newMember = new Member(_memberIdCounter, name, email);
            _members.Add(newMember);
            _memberIdCounter++;
            SaveToJson();
        }

        public bool BorrowBook(int bookId, int memberId, int days, out string message)
        {
            if (days < 1 || days > BorrowRecord.MaxBorrowDays)
            {
                message = $"A book can be borrowed for 1 to {BorrowRecord.MaxBorrowDays} days only.";
                return false;
            }

            Book? book = FindBookById(bookId);
            if (book == null)
            {
                message = $"Book with ID {bookId} does not exist.";
                return false;
            }

            if (!book.IsAvailable)
            {
                message = $"\"{book.Title}\" is already borrowed.";
                return false;
            }

            Member? member = FindMemberById(memberId);
            if (member == null)
            {
                message = $"Member with ID {memberId} is not registered.";
                return false;
            }

            // Update book status and record the loan with a due date
            book.IsAvailable = false;
            DateTime borrowDate = DateTime.Now;
            DateTime dueDate = borrowDate.AddDays(days);

            BorrowRecord record = new BorrowRecord(book.Id, member.Id, borrowDate, dueDate);
            _borrowRecords.Add(record);
            SaveToJson();

            message = $"\"{book.Title}\" borrowed by {member.FullName}. Due Date: {dueDate:dd-MMM-yyyy}";
            return true;
        }

        public bool ReturnBook(int bookId, out string message)
        {
            Book? book = FindBookById(bookId);
            if (book == null)
            {
                message = $"Book with ID {bookId} does not exist.";
                return false;
            }

            if (book.IsAvailable)
            {
                message = $"\"{book.Title}\" is already in the library (not borrowed).";
                return false;
            }

            // Find the active borrow record, work out any fine, then remove it
            decimal fine = 0;
            int daysLate = 0;
            for (int i = 0; i < _borrowRecords.Count; i++)
            {
                if (_borrowRecords[i].BookId == bookId)
                {
                    daysLate = _borrowRecords[i].DaysLate();
                    fine = _borrowRecords[i].CalculateFine();
                    _borrowRecords.RemoveAt(i);
                    break;
                }
            }

            book.IsAvailable = true;
            SaveToJson();
            message = $"\"{book.Title}\" has been returned successfully.";
            if (fine > 0)
            {
                message += $" Returned {daysLate} day(s) late. FINE TO PAY: Rs. {fine}";
            }
            else
            {
                message += " Returned on time. No fine.";
            }
            return true;
        }

        public List<Book> SearchBooks(string searchTerm)
        {
            List<Book> matchingBooks = new List<Book>();

            foreach (Book book in _books)
            {
                bool matchesTitle = book.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase);
                bool matchesAuthor = book.Author.Contains(searchTerm, StringComparison.OrdinalIgnoreCase);
                bool matchesGenre = book.Genre.Contains(searchTerm, StringComparison.OrdinalIgnoreCase);

                if (matchesTitle || matchesAuthor || matchesGenre)
                {
                    matchingBooks.Add(book);
                }
            }

            return matchingBooks;
        }

        public List<Book> GetBooksByStatus(bool isAvailable)
        {
            List<Book> filteredBooks = new List<Book>();

            foreach (Book book in _books)
            {
                if (book.IsAvailable == isAvailable)
                {
                    filteredBooks.Add(book);
                }
            }

            return filteredBooks;
        }

        public List<BorrowRecord> GetOverdueRecords()
        {
            List<BorrowRecord> overdueList = new List<BorrowRecord>();

            foreach (BorrowRecord record in _borrowRecords)
            {
                if (record.IsOverdue())
                {
                    overdueList.Add(record);
                }
            }

            return overdueList;
        }

        // Helper methods used internally and by the UI
        public Book? FindBookById(int id)
        {
            foreach (Book book in _books)
            {
                if (book.Id == id)
                {
                    return book;
                }
            }
            return null;
        }

        public Member? FindMemberById(int id)
        {
            foreach (Member member in _members)
            {
                if (member.Id == id)
                {
                    return member;
                }
            }
            return null;
        }

        public List<Member> GetAllMembers()
        {
            return _members;
        }
    }
}
