# 📚 Library Book Studio

A C# console application to manage a small library: add books, register members, borrow and return books, search the catalogue, track overdue books and calculate late fines. All data is saved automatically to a JSON file.

## Features

| # | Menu option | What it does |
|---|-------------|--------------|
| 1 | Display Available & Borrowed Books | Shows the borrowing rules notice, then lists available and borrowed books |
| 2 | Display Overdue Books | Lists overdue books with the borrower, due date, days late and fine |
| 3 | View Registered Members | Lists all registered members |
| 4 | Search Books | Case-insensitive search by title, author or genre |
| 5 | Add Book | Adds a book with a genre chosen from a fixed list |
| 6 | Register Library Member | Registers a member (name and email) |
| 7 | Borrow Book | Borrows an available book for 1–7 days |
| 8 | Return Book | Returns a book and shows any fine to pay |
| 9 | Exit | Closes the application |

## Borrowing rules and fines

- A book can be borrowed for a **maximum of 7 days**.
- `Due date = borrow date + borrow days`.
- A book is overdue only **after** the due date has passed.
- **Fine = days late × Rs. 5**

  Example: due 13 Dec, returned 18 Dec → 5 days late → 5 × 5 = **Rs. 25**.
- The notice with these rules is shown at the top of option 1.

The limit and the fine rate are constants (`MaxBorrowDays` and `FinePerDay`) in `Models/BorrowRecord.cs`.

## Data storage

Everything you enter is saved to `library_data.json` after each change (add, register, borrow, return) and loaded again when the program starts.

- The file is created next to the compiled program (for example `bin/Debug/net10.0/`). The exact path is printed when the program starts.
- On the first run, with no file present, sample data is created (3 books, 2 members and 1 overdue loan).
- Delete `library_data.json` to reset to the sample data.

## Project structure

```
LibraryBookStudio/
├── Program.cs                     # Entry point
├── LibraryBookStudio.csproj       # Project file (.NET 10)
├── Models/
│   ├── LibraryEntity.cs           # Abstract base class (Id, GetSummary, DisplayDetails)
│   ├── Book.cs                    # Book : LibraryEntity
│   ├── Member.cs                  # Member : LibraryEntity
│   └── BorrowRecord.cs            # Loan details, overdue check, fine calculation
├── Interfaces/
│   └── ILibraryOperations.cs      # Contract for library operations
├── Services/
│   ├── LibraryManager.cs          # Business logic and data collections
│   └── JsonStorage.cs             # Save / load the JSON file
└── UI/
    ├── ConsoleMenu.cs             # Menu and screens
    └── InputValidator.cs          # Safe console input helpers
```

The code is split into three layers: **UI** (input and output), **Services** (rules and data) and **Models** (the data itself).

## OOP concepts used

- **Encapsulation:** private fields exposed through properties (`Book`, `Member`).
- **Inheritance:** `Book` and `Member` inherit from `LibraryEntity` and call `base(id)`.
- **Abstraction:** `LibraryEntity.GetSummary()` is abstract, so each child must implement it.
- **Polymorphism:** `DisplayDetails()` prints a book line or a member line depending on the real object.
- **Interface:** `LibraryManager` implements `ILibraryOperations`.
- **Generics:** `PrintEntities<T>() where T : LibraryEntity`.
- **Collections:** `List<T>` for books, members and records, and a `string[]` array for genres.

## Getting started

### Requirements

- [.NET SDK 10](https://dotnet.microsoft.com/download) (the project targets `net10.0`)

### Run

```bash
git clone https://github.com/07pavan/LibraryBookStudio.git
cd LibraryBookStudio
dotnet run
```

## Example session

```
==========================================
           LIBRARY BOOK STUDIO
==========================================
1. Display Available & Borrowed Books
2. Display Overdue Books
3. View Registered Members
4. Search Books (Title / Author / Genre)
5. Add Book
6. Register Library Member
7. Borrow Book
8. Return Book
9. Exit
==========================================
Choose an option (1-9):
```

## Possible improvements

- Limit how many books one member can borrow.
- Store a history of past loans and fines.
- Cap the fine at the price of the book.
- Prevent duplicate books and duplicate member emails.
- Stronger email validation.
