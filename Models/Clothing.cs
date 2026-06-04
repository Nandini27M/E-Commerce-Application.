public class Clothing : Product
{
    public Clothing(
        int productId,
        string productName,
        double price)
        : base(productId, productName, price)
    {
    }

    public override double CalculateDiscount()
    {
        return Price * 0.20;
    }
}