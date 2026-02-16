using System;
using System.Collections.Generic;
using System.Text;


public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string ISBN { get; set; }

    // Constructor to ensure every book has the required info
    public Book (string title, string author, string isbn)
    {
        Title = title; 
        Author = author;
        ISBN = isbn;
    }

    public void Display()
    {
        Console.WriteLine($"'{Title}' by {Author} (ISBN: {ISBN})");
    }
}
