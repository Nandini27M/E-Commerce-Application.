public class Electronics : Product
{
    public Electronics(
        int productId,
        string productName,
        double price)
        : base(productId, productName, price)
    {
    }

    public override double CalculateDiscount()
    {
        return Price * 0.10;
    }
}