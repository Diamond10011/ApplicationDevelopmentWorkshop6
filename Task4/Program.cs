namespace Task4;
public class Program
{
    public static void Main(string[] args)
    {
        // Task 1: Selecting / Projection
        Console.WriteLine("=== Task 1: Selecting / Projection ===");
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        // Selecting list and returning squares of even numbers
        var SquaredEvenNumbers = numbers
            .Select(n => n * n)
            .ToList();
        Console.WriteLine(string.Join(", ", SquaredEvenNumbers));
        
        // Task 2: Filtering (Where)
        Console.WriteLine("\n=== Task 2: Filtering (Where) ===");
        // Creating list of books
        List<Book> books = new List<Book>
        {
            new ("C# Basics", 500),
            new ("Advanced C#", 1500),
            new ("LINQ Mastery", 2000),
            new ("Design Patterns", 800),
            new ("Clean Code", 1200)
        };
        // Filtering books with price greater than 1000
        var premiumBooks = books
            .Where(b => b.Price > 1000)
            .ToList();
        
        Console.WriteLine("Premium Books (Price > Rs. 1000):");
        // Displaying filtered books
        foreach (var book in premiumBooks)
        {
            Console.WriteLine($"Title: {book.Title}, Price: Rs. {book.Price}");
        }
        
        // Task 3: Sorting (OrderBy)
        Console.WriteLine("\n=== Task 3: Sorting (OrderBy) ===");
        // Creating list of students
        List<Student> students = new List<Student>
        {
            new ("Diamond"),
            new ("Ahmed"),
            new ("Mona"),
            new ("Bilal"),
            new ("Isha")
        };
        // Sorting students by name alphabetically
        var sortedStudents = students
            .OrderBy(s => s.Name)
            .ToList();
        
        Console.WriteLine("Students sorted alphabetically:");
        // Displaying sorted students
        foreach (var student in sortedStudents)
        {
            Console.WriteLine(student.Name);
        }
    }
}