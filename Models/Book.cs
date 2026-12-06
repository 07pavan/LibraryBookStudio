namespace LibraryBookStudio.Models
{
    public class Book : LibraryEntity
    {
        // Encapsulated private fields
        private string _title;
        private string _author;
        private string _genre;
        private bool _isAvailable;

        // Public properties
        public string Title
        {
            get { return _title; }
            set { _title = value; }
        }

        public string Author
        {
            get { return _author; }
            set { _author = value; }
        }

        public string Genre
        {
            get { return _genre; }
            set { _genre = value; }
        }

        public bool IsAvailable
        {
            get { return _isAvailable; }
            set { _isAvailable = value; }
        }

        // Constructor calling the base class constructor using 'base(id)'
        public Book(int id, string title, string author, string genre, bool isAvailable)
            : base(id)
        {
            _title = title;
            _author = author;
            _genre = genre;
            _isAvailable = isAvailable;
        }

        // Polymorphism: Overriding the abstract method from LibraryEntity
        public override string GetSummary()
        {
            string statusText = _isAvailable ? "Available" : "Borrowed";
            return $"[Book ID: {Id}] \"{_title}\" by {_author} | Genre: {_genre} | Status: {statusText}";
        }
    }
}
