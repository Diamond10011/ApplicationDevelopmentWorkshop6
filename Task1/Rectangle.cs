using System;

namespace Task1;

public class Rectangle
{
    // Private fields
    private double length;
    private double breadth;
    // Public properties for getting and setting length and breadth
    public double Length
    {
        get => length;
        set => length = value;
    }
    public double Breadth
    {
        get => breadth;
        set => breadth = value;
    }
    // Method to calculate area
    public double GetArea() => length*breadth;
    // Method to display rectangle details
    public string ShowDetails()=>$"Length: {length}, Breadth: {breadth}, Area: {GetArea()}, Perimeter: {GetPerimeter()}";
    // Method to calculate perimeter
    public double GetPerimeter() => 2 * (length + breadth);
    
}
