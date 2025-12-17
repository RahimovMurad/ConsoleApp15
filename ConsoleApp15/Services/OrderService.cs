class OrderService
{
    private readonly IRepository<Product> _productRepo;
    private readonly IDiscount _discount;

    public OrderService(IRepository<Product> productRepo, IDiscount discount)
    {
        _productRepo = productRepo;
        _discount = discount;
    }

    public void Checkout(Order order)
    {
        decimal total = order.Products.Sum(p => p.Price);
        total = _discount.ApplyDiscount(total);
        Console.WriteLine($"Ümumi məbləğ: {total}");
    }
}