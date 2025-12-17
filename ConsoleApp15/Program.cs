class NoDiscount : IDiscount
{
    public decimal ApplyDiscount(decimal total) => total;
}

class SummerDiscount : IDiscount
{
    public decimal ApplyDiscount(decimal total) => total * 0.9m;
}

class Program
{
    static void Main()
    {
        var repo = new ProductRepository();
        repo.Add(new Product { Id = 1, Name = "Laptop", Price = 2000 });
        repo.Add(new Product { Id = 2, Name = "Phone", Price = 800 });

        var order = new Order();
        order.Products.AddRange(repo.GetAll());

        
        var discount = new SummerDiscount();
        var orderService = new OrderService(repo, discount);
        orderService.Checkout(order);

        Action<string> notify = msg => Console.WriteLine("Notification: " + msg);
        notify("Sifariş tamamlandı!");
    }
}