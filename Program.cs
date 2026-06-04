List<Product> products = new()
{
    new Electronics(1, "Laptop", 50000),
    new Clothing(2, "T-Shirt", 1000),
    new Grocery(3, "Rice Bag", 2000)
};

foreach(var product in products)
{
    product.DisplayProduct();

    double discount =
        product.CalculateDiscount();

    double finalPrice =
        product is Electronics
        ? 50000 - discount
        : product is Clothing
        ? 1000 - discount
        : 2000 - discount;

    Console.WriteLine($"Discount: {discount}");
    Console.WriteLine($"Final Price: {finalPrice}");

    Console.WriteLine();
}
