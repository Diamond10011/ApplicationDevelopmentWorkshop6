namespace Task6;

public class Program
{
    public static void Main(string[] args)
    {
        // Sample data
        var bookings = new List<TravelCompany>()
        {
            new TravelCompany { CustomerName="Amit", Destination="Bangkok", Price=25000, DurationInDays=5, IsInternational=true },
            new TravelCompany { CustomerName="Sita", Destination="Pokhara", Price=8000, DurationInDays=3, IsInternational=false },
            new TravelCompany { CustomerName="Hari", Destination="Dubai", Price=45000, DurationInDays=7, IsInternational=true },
            new TravelCompany { CustomerName="Gita", Destination="Chitwan", Price=15000, DurationInDays=5, IsInternational=false },
            new TravelCompany { CustomerName="Ram", Destination="Malaysia", Price=18000, DurationInDays=3, IsInternational=true },
            new TravelCompany { CustomerName="Jai", Destination="Kathmandu", Price=18000, DurationInDays=8, IsInternational=false }
        };
        // LINQ Query Operations to filter bookings with price > 10000 and duration > 4 days
        var filtered = bookings
           .Where(b => b.Price > 10000)
           .Where(b => b.DurationInDays > 4)
           .ToList();
        // Projecting required fields and categorizing as International or Domestic
        var projected = filtered
         .Select(b => new
         {
             b.CustomerName,
             b.Destination,
             Category = b.IsInternational ? "International" : "Domestic",
             b.Price
         })
         .ToList();
        // Sorting: Domestic first, then by Price ascending
        var sortedResult = projected
          .OrderBy(p => p.Category == "International") // Domestic first
          .ThenBy(p => p.Price)
          .ToList();

        Console.WriteLine("=== Clean Summary Report ===\n");
        // Displaying the final sorted result
        foreach (var item in sortedResult)
        {
            Console.WriteLine(
                $"Customer: {item.CustomerName}\n" +
                $"Destination: {item.Destination}\n" +
                $"Category: {item.Category}\n" +
                $"Price: Rs. {item.Price}\n" +
                "-----------------------------------"
            );
        }
    }
}