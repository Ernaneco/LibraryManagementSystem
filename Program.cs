// Set up the main program structure
// You might need to add 'using LibraryManagementSystem' if your class is in a namespace
List<Book> library = new List<Book>();
bool isRunning = true;

Console.WriteLine("--- Library Book Management System ---");

while (isRunning)
{
    DisplayMenu();
    string? choice = Console.ReadLine();

    switch(choice)
    {
        case "1":
            AddBook();
            break;
        case "2":
            ViewAllBooks();
            break;
        case "3":
            SearchByTitle();
            break;
        case "4":
            CheckOut();
            break;
        case "5":
            ReturnBook();
            break;
        case "6":
            isRunning = false;
            break;
        default:
            Console.WriteLine("Invalid option. Please try again.");
            break;
    }
}
void DisplayMenu()
{
    Console.WriteLine("\nMenu:");
    Console.WriteLine("1. Add a new book");
    Console.WriteLine("2. View all books");
    Console.WriteLine("3. Search for a book by title");
    Console.WriteLine("4. Check Out Book");
    Console.WriteLine("5. Return Book");
    Console.WriteLine("6. Exit");
    Console.Write("Enter your choice: ");
}

void AddBook()
{
    Console.Write("Enter Title: ");
    string title = Console.ReadLine();

    Console.Write("Enter Author: ");
    string author = Console.ReadLine();

    Console.Write("Enter ISBN: ");
    string isbn = Console.ReadLine();

    // Prevent duplicate ISBNs
    foreach (Book book in library)
    {
        if (book.ISBN == isbn)
        {
            Console.WriteLine("A book with that ISBN already exists. Book not added.");
            return;
        }
    }

    if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author) || string.IsNullOrWhiteSpace(isbn))
    {
        Console.WriteLine("Book details cannot be empty. Book not added.");
        return;
    }
    // Create a new Book object using our Constructor
    Book newBook = new Book(title, author,isbn);
    library.Add(newBook);

    Console.WriteLine("Book added succesfully!");
}

void ViewAllBooks()
{
    Console.WriteLine("\n--- All Books in Library ---");
    
    if (library.Count == 0)
    {
        Console.WriteLine("The library is currently empty.");
        return;
    }

    foreach (Book book in library)
    {
        book.Display(); // Calling the instance method on each book object
    }
}

void SearchByTitle()
{
    Console.Write("Enter a title to search for: ");
    string searchTerm = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(searchTerm)) 
    {
        Console.WriteLine("Search term cannot be empty.");
        return;
    }

    List<Book> foundBooks = new List<Book>();
    foreach (Book book in library)
    {
        // We use StringComparison.OrdinalIgnoreCase for a case-insensitive search
        if (book.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
        {
            foundBooks.Add(book);
        }
    }
    Console.WriteLine("\n--- Search Results ---");
    if (foundBooks.Count == 0)
    {
        Console.WriteLine("No books found matching that title.");
    }
    else
    {
        foreach (Book book in foundBooks)
        {
            book.Display();
        }
    }
}

void CheckOut()
{
    Console.Write("Enter the ISBN of the book to check out: ");
    string isbn = Console.ReadLine();
    
    if (string.IsNullOrWhiteSpace(isbn))
    {
        Console.WriteLine("ISBN cannot be empty.");
        return;
    }
    
    foreach (Book book in library)
    {
        if (book.ISBN == isbn && book.IsCheckedOut == false)
        {
            Console.WriteLine($"Book {book.Title} found and available. Checking out...");
            book.IsCheckedOut = true;
            return;
        }
        else if (book.ISBN == isbn && book.IsCheckedOut == true)
        {
            Console.WriteLine($"Book {book.Title} found but already checked out.");
            return;
        }
        else
        {
            Console.WriteLine("No book found with that ISBN.");
            return;
        }
    }
}

void ReturnBook()
{
    Console.Write("Enter the ISBN of the book to return: ");
    string isbn = Console.ReadLine();
    
    if (string.IsNullOrWhiteSpace(isbn))
    {
        Console.WriteLine("ISBN cannot be empty.");
        return;
    }
    
    foreach (Book book in library)
    {
        if (book.ISBN == isbn && book.IsCheckedOut == true)
        {
            Console.WriteLine($"Book {book.Title} found and currently checked out. Returning...");
            book.IsCheckedOut = false;
            return;
        }
        else if (book.ISBN == isbn && book.IsCheckedOut == false)
        {
            Console.WriteLine($"Book {book.Title} found but it was not checked out.");
            return;
        }
        else
        {
            Console.WriteLine("No book found with that ISBN.");
            return;
        }
    }
}
