using CQRS.Entity;

namespace CQRS.Data
{
    public class FakeDataForProducts
    {
        public static List<Product> Products = new List<Product>();

        public FakeDataForProducts()
        {
            Products.Add(new Product { Id = 1, Name = "Product 1" });
            Products.Add(new Product { Id = 2, Name = "Product 2" });
            Products.Add(new Product { Id = 3, Name = "Product 3" });
            Products.Add(new Product { Id = 4, Name = "Product 4" });
            Products.Add(new Product { Id = 5, Name = "Product 5" });
        }

        public async Task AddProduct(Product product)
        {
            Products.Add(product);
            await Task.CompletedTask;
        }

        public async Task<IEnumerable<Product>> GetAllProducts()
        {
            return await Task.FromResult(Products);
        }

        public async Task<Product?> GetProductById(int id)
        {
            var product = Products.FirstOrDefault(p => p.Id == id);
            return await Task.FromResult(product);
        }

    }
}
