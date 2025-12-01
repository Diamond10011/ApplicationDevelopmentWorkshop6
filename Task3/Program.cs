namespace Task3;
class Program
{
    static void Main(string[] args)
    {
        int[] numbers = { 15, 24, 30, 46, 5, 6, 7, 81, 9, 10 }; // Sample array of numbers
        Console.WriteLine("Even Numbers:");
        ProcessNumbers(numbers, n => n % 2 == 0); // Condition for even numbers
        Console.WriteLine("Numbers Greater Than 10:");
        ProcessNumbers(numbers, n => n > 10); // Condition for numbers greater than 10
    }
    // Method that processes numbers based on a given condition
    public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
    {
        foreach (int number in numbers)
        {
            if (condition(number))
            {
                Console.WriteLine(number);
            }
        }
    }
}