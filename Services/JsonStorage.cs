using System.Text.Json;
using LibraryBookStudio.Models;

namespace LibraryBookStudio.Services
{
    // Plain data holders that map 1:1 to the JSON file
    public class BookData
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public string Genre { get; set; } = "";
        public bool IsAvailable { get; set; }
    }

    public class MemberData
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
    }

    public class BorrowRecordData
    {
        public int BookId { get; set; }
        public int MemberId { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
    }

    public class LibraryData
    {
        public int NextBookId { get; set; } = 1;
        public int NextMemberId { get; set; } = 1;
        public List<BookData> Books { get; set; } = new List<BookData>();
        public List<MemberData> Members { get; set; } = new List<MemberData>();
        public List<BorrowRecordData> BorrowRecords { get; set; } = new List<BorrowRecordData>();
    }

    public static class JsonStorage
    {
        private static readonly JsonSerializerOptions _options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public static string FilePath { get; } =
            Path.Combine(AppContext.BaseDirectory, "library_data.json");

        public static bool FileExists()
        {
            return File.Exists(FilePath);
        }

        public static LibraryData? Load()
        {
            try
            {
                string json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<LibraryData>(json, _options);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WARNING] Could not read {FilePath}: {ex.Message}");
                return null;
            }
        }

        public static void Save(LibraryData data)
        {
            try
            {
                string json = JsonSerializer.Serialize(data, _options);
                File.WriteAllText(FilePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WARNING] Could not save data: {ex.Message}");
            }
        }
    }
}
