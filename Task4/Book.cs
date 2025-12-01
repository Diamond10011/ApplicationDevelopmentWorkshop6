using System;

namespace Task4;

public class Book
{
    // Encapsulating Title and Price properties
    public string? Title { get; set; }
    public int Price { get; set; }

    public Book(string title, int price)
    {
        Title = title;
        Price = price;
    }
    
}
