using LibraryBookStudio.Services;
using LibraryBookStudio.UI;

namespace LibraryBookStudio
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LibraryManager libraryManager = new LibraryManager();
            ConsoleMenu menu = new ConsoleMenu(libraryManager);
            menu.Start();
        }
    }
}
