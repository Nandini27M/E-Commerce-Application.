public class Grocery : Product
{
    public Grocery(
        int productId,
        string productName,
        double price)
        : base(productId, productName, price)
    {
    }

    public override double CalculateDiscount()
    {
        return Price * 0.05;
    }
}