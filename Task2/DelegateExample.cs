using System;

namespace Task2;

public class DelegateExample
{
    // Delegate definitions
    public delegate int Calaculate(int a, int b);
    public delegate double DiscountStrategy(double price); 
    // Methods to Add and Subtract two integers
    public  int Add(int a, int b) => a + b;
    public  int Subtract(int a, int b) => a - b;
    // Methods to apply different discount strategies
    public  double SeasonalDiscount(double price) => price -(price * 0.1);
    public  double FestiveDiscount(double price) => price -(price *0.2);
    public  double NoDiscount(double price) => price;
    // Method to calculate final price using a discount strategy
    public double CalculateFinalPrice(double price, DiscountStrategy discountStrategy) => discountStrategy(price);
}
