namespace Task5;

public class CashierSale
{
    // Properties for Name and Sales
    public string Name { get; set; }
    public decimal Sales { get; set; }

    public CashierSale(string name, decimal sales)
    {
        Name = name;
        Sales = sales;
    }
}
