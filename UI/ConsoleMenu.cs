using LibraryBookStudio.Models;
using LibraryBookStudio.Services;

namespace LibraryBookStudio.UI
{
    public class ConsoleMenu
    {
        private readonly LibraryManager _libraryManager;

        public ConsoleMenu(LibraryManager libraryManager)
        {
            _libraryManager = libraryManager;
        }

        public void Start()
        {
            bool isRunning = true;
            Console.WriteLine($"Data file: {JsonStorage.FilePath}");

            while (isRunning)
            {
                PrintMenuOptions();
                int choice = InputValidator.GetIntInRange("Choose an option (1-9): ", 1, 9);
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        DisplayAvailableAndBorrowedBooks();
                        break;
                    case 2:
                        DisplayOverdueBooks();
                        break;
                    case 3:
                        DisplayAllMembers();
                        break;
                    case 4:
                        SearchBooksFlow();
                        break;
                    case 5:
                        AddBookFlow();
                        break;
                    case 6:
                        RegisterMemberFlow();
                        break;
                    case 7:
                        BorrowBookFlow();
                        break;
                    case 8:
                        ReturnBookFlow();
                        break;
                    case 9:
                        isRunning = false;
                        Console.WriteLine("Thank you for using Library Book Studio!");
                        break;
                }

                if (choice != 9)
                {
                    Console.WriteLine("\nPress Enter to return to the menu...");
                    Console.ReadLine();
                }
            }
        }

        private void PrintMenuOptions()
        {
            Console.WriteLine("\n==========================================");
            Console.WriteLine("           LIBRARY BOOK STUDIO            ");
            Console.WriteLine("==========================================");
            Console.WriteLine("1. Display Available & Borrowed Books");
            Console.WriteLine("2. Display Overdue Books");
            Console.WriteLine("3. View Registered Members");
            Console.WriteLine("4. Search Books (Title / Author / Genre)");
            Console.WriteLine("5. Add Book");
            Console.WriteLine("6. Register Library Member");
            Console.WriteLine("7. Borrow Book");
            Console.WriteLine("8. Return Book");
            Console.WriteLine("9. Exit");
            Console.WriteLine("==========================================");
        }

        private void AddBookFlow()
        {
            Console.WriteLine("--- Add a New Book ---");
            string title = InputValidator.GetValidString("Enter Book Title: ");
            string author = InputValidator.GetValidString("Enter Author Name: ");

            // Display genres stored in the string[] array
            string[] genres = _libraryManager.GetSupportedGenres();
            Console.WriteLine("Select a Genre:");
            for (int i = 0; i < genres.Length; i++)
            {
                Console.WriteLine($"  {i + 1}. {genres[i]}");
            }
            int genreChoice = InputValidator.GetIntInRange($"Enter genre number (1-{genres.Length}): ", 1, genres.Length);
            string selectedGenre = genres[genreChoice - 1];

            bool isAvailable = InputValidator.GetYesOrNo("Is the book available right now?");

            _libraryManager.AddBook(title, author, selectedGenre, isAvailable);
            InputValidator.ShowSuccess($"Book \"{title}\" added under {selectedGenre}.");
        }

        private void RegisterMemberFlow()
        {
            Console.WriteLine("--- Register Library Member ---");
            string name = InputValidator.GetValidString("Enter Member Full Name: ");
            string email = InputValidator.GetValidString("Enter Member Email: ");

            if (!email.Contains('@') || !email.Contains('.'))
            {
                InputValidator.ShowError("Invalid email format. Registration aborted.");
                return;
            }

            _libraryManager.RegisterMember(name, email);
            InputValidator.ShowSuccess($"Member \"{name}\" registered successfully.");
        }

        private void BorrowBookFlow()
        {
            Console.WriteLine("--- Borrow a Book ---");
            int bookId = InputValidator.GetValidPositiveInt("Enter Book ID: ");
            int memberId = InputValidator.GetValidPositiveInt("Enter Member ID: ");
            int loanDays = InputValidator.GetIntInRange($"Enter borrow duration in days (1-{BorrowRecord.MaxBorrowDays}): ", 1, BorrowRecord.MaxBorrowDays);

            bool success = _libraryManager.BorrowBook(bookId, memberId, loanDays, out string message);
            if (success)
            {
                InputValidator.ShowSuccess(message);
            }
            else
            {
                InputValidator.ShowError(message);
            }
        }

        private void ReturnBookFlow()
        {
            Console.WriteLine("--- Return a Book ---");
            int bookId = InputValidator.GetValidPositiveInt("Enter Book ID to return: ");

            bool success = _libraryManager.ReturnBook(bookId, out string message);
            if (success)
            {
                InputValidator.ShowSuccess(message);
            }
            else
            {
                InputValidator.ShowError(message);
            }
        }

        private void SearchBooksFlow()
        {
            Console.WriteLine("--- Search Books ---");
            string keyword = InputValidator.GetValidString("Enter Title, Author, or Genre keyword: ");
            List<Book> results = _libraryManager.SearchBooks(keyword);

            if (results.Count == 0)
            {
                Console.WriteLine("No matching books found.");
                return;
            }

            Console.WriteLine($"\nFound {results.Count} book(s):");
            PrintEntities(results);
        }

        // Notice / disclaimer shown at the top of the book list
        private void PrintBorrowingNotice()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("==========================================================");
            Console.WriteLine(" NOTICE - BORROWING RULES");
            Console.WriteLine("==========================================================");
            Console.WriteLine($" * You can borrow any available book for a maximum of {BorrowRecord.MaxBorrowDays} days.");
            Console.WriteLine($" * A book cannot be kept for more than {BorrowRecord.MaxBorrowDays} days.");
            Console.WriteLine(" * The book must be returned on or before the due date.");
            Console.WriteLine($" * DISCLAIMER: If it is returned late, a fine of Rs. {BorrowRecord.FinePerDay} per day");
            Console.WriteLine("   will be charged for every day after the due date.");
            Console.WriteLine("==========================================================\n");
            Console.ResetColor();
        }

        private void DisplayAvailableAndBorrowedBooks()
        {
            PrintBorrowingNotice();

            List<Book> availableBooks = _libraryManager.GetBooksByStatus(true);
            List<Book> borrowedBooks = _libraryManager.GetBooksByStatus(false);

            Console.WriteLine("--- AVAILABLE BOOKS ---");
            if (availableBooks.Count == 0)
            {
                Console.WriteLine("  No available books.");
            }
            else
            {
                PrintEntities(availableBooks);
            }

            Console.WriteLine("\n--- BORROWED BOOKS ---");
            if (borrowedBooks.Count == 0)
            {
                Console.WriteLine("  No borrowed books.");
            }
            else
            {
                PrintEntities(borrowedBooks);
            }
        }

        private void DisplayOverdueBooks()
        {
            Console.WriteLine("--- OVERDUE BOOKS ---");
            List<BorrowRecord> overdueRecords = _libraryManager.GetOverdueRecords();

            if (overdueRecords.Count == 0)
            {
                Console.WriteLine("  No overdue books right now.");
                return;
            }

            Console.WriteLine($"  {overdueRecords.Count} overdue book(s):");
            foreach (BorrowRecord record in overdueRecords)
            {
                Book? book = _libraryManager.FindBookById(record.BookId);
                Member? member = _libraryManager.FindMemberById(record.MemberId);

                string bookText = book != null ? $"\"{book.Title}\" (ID: {book.Id})" : $"Unknown book (ID: {record.BookId})";
                string memberText = member != null ? member.FullName : $"Unknown member (ID: {record.MemberId})";

                Console.WriteLine($"  {bookText} | Borrowed by: {memberText} | Due: {record.DueDate:dd-MMM-yyyy} | {record.DaysLate()} days late | Fine: Rs. {record.CalculateFine()}");
            }
        }

        private void DisplayAllMembers()
        {
            Console.WriteLine("--- REGISTERED MEMBERS ---");
            List<Member> members = _libraryManager.GetAllMembers();
            if (members.Count == 0)
            {
                Console.WriteLine("  No members registered yet.");
                return;
            }
            Console.WriteLine($"  Total members: {members.Count}");
            PrintEntities(members);
        }

        // Polymorphic helper method: accepts any list of classes inheriting from LibraryEntity
        private void PrintEntities<T>(List<T> entities) where T : LibraryEntity
        {
            foreach (LibraryEntity entity in entities)
            {
                Console.Write("  ");
                entity.DisplayDetails();
            }
        }
    }
}
