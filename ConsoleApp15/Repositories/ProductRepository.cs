class ProductRepository:IRepository<Product>
{
    private List<Product> _products = new List<Product>();
    public void Add(Product item)
    {
        _products.Add(item);
    }

    public List<Product> GetAll()
    {
        return _products;
    }
}
