namespace LibraryBookStudio.Models
{
    public class BorrowRecord
    {
        public int BookId { get; set; }
        public int MemberId { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }

        // Fine rule: Rs. 5 for every day the book is kept after the due date
        public const decimal FinePerDay = 5m;

        // A book can be kept for at most this many days
        public const int MaxBorrowDays = 7;

        public BorrowRecord(int bookId, int memberId, DateTime borrowDate, DateTime dueDate)
        {
            BookId = bookId;
            MemberId = memberId;
            BorrowDate = borrowDate;
            DueDate = dueDate;
        }

        // Method to check if the current date has passed the due date
        public bool IsOverdue()
        {
            return DateTime.Now.Date > DueDate.Date;
        }

        // Number of days after the due date (0 if not late)
        public int DaysLate()
        {
            int days = (DateTime.Now.Date - DueDate.Date).Days;
            return days > 0 ? days : 0;
        }

        // Fine = days late x fine per day
        public decimal CalculateFine()
        {
            return DaysLate() * FinePerDay;
        }
    }
}
