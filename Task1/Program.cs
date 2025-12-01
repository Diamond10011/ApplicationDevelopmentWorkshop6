namespace Task1;
class Program
{
    static void Main(string[] args)
    {
        Rectangle rectangle = new Rectangle(); // Create a Rectangle object
        rectangle.Length = 5;
        rectangle.Breadth = 3;
        Console.WriteLine(rectangle.ShowDetails()); // Display rectangle details
    }
}