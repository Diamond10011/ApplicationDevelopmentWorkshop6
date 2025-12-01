namespace Task2;
class Program
{
    
    static void Main(string[] args)
    {
        DelegateExample delegateExample = new DelegateExample(); // Create an object of DelegateExample
        DelegateExample.Calaculate calculate; // Define delegate instance
        calculate = delegateExample.Add; // referencing Add method to delegate
        Console.WriteLine("Addition: " + calculate(10, 5));
        calculate = delegateExample.Subtract; // referencing Subtract method to delegate
        Console.WriteLine("Subtraction: " + calculate(10, 5));
        DelegateExample.DiscountStrategy discountStrategy; // Define discount strategy delegate
        double price = 100.0;
        discountStrategy = delegateExample.NoDiscount; // referencing NoDiscount method to delegate
        Console.WriteLine("No Discount: " + delegateExample.CalculateFinalPrice(price, discountStrategy));
        discountStrategy = delegateExample.SeasonalDiscount; // referencing SeasonalDiscount method to delegate
        Console.WriteLine("Seasonal Discount: " + delegateExample.CalculateFinalPrice(price, discountStrategy));
        discountStrategy = delegateExample.FestiveDiscount; // referencing FestiveDiscount method to delegate
        Console.WriteLine("Festive Discount: " + delegateExample.CalculateFinalPrice(price, discountStrategy)); 
        Console.WriteLine("Final Price: " + delegateExample.CalculateFinalPrice(price, delegateExample.FestiveDiscount));
        Console.WriteLine("Final Price With 30% discount: " + delegateExample.CalculateFinalPrice(price, price=> price - (price * 0.3))); // Using lambda expression for 30% discount
    }
}