namespace LibraryBookStudio.Models
{
    // Base class shared by Book and Member
    public abstract class LibraryEntity
    {
        private int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        // Constructor
        protected LibraryEntity(int id)
        {
            _id = id;
        }

        // Abstract method: child classes MUST provide their own implementation
        public abstract string GetSummary();

        // Virtual method: child classes CAN override this behavior
        public virtual void DisplayDetails()
        {
            Console.WriteLine(GetSummary());
        }
    }
}
