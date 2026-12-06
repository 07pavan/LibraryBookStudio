namespace LibraryBookStudio.Models
{
    public class Member : LibraryEntity
    {
        private string _fullName;
        private string _email;

        public string FullName
        {
            get { return _fullName; }
            set { _fullName = value; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        public Member(int id, string fullName, string email)
            : base(id)
        {
            _fullName = fullName;
            _email = email;
        }

        // Polymorphism: Overriding GetSummary() for a Member
        public override string GetSummary()
        {
            return $"[Member ID: {Id}] Name: {_fullName} | Email: {_email}";
        }
    }
}
