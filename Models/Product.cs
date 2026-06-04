public abstract class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; }

    protected double Price;

    public Product(
        int productId,
        string productName,
        double price)
    {
        ProductId = productId;
        ProductName = productName;
        Price = price;
    }

    public abstract double CalculateDiscount();

    public virtual void DisplayProduct()
    {
        Console.WriteLine($"Product: {ProductName}");
        Console.WriteLine($"Original Price: {Price}");
    }
}