namespace ProductManagement.Services
{
    using ProductManagement.Models;

    public class ProductService : IProductService
    {
        private static List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Description = "Gaming laptop", Price = 15000, Quantity = 5, Category = "Electronics", ImagePath = "https://i.pinimg.com/736x/5e/f9/e3/5ef9e3a3707f46b33c19822104fc630a.jpg" },
            new Product { Id = 2, Name = "Phone", Description = "Smartphone", Price = 8000, Quantity = 10, Category = "Electronics", ImagePath = "https://i.pinimg.com/736x/8d/cb/d2/8dcbd2e7532bee58205b0192399e1dcd.jpg" },
            new Product { Id = 3, Name = "Book", Description = "Programming book", Price = 500, Quantity = 20, Category = "Books", ImagePath = "https://i.pinimg.com/736x/4f/40/71/4f40710ff75dc2e9d70f03b206a52d7a.jpg" }
        };
        private static int _nextId = 4;

        public List<Product> GetAllProducts()
        {
            return _products;
        }

        public Product? GetProductById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public Product CreateProduct(Product product)
        {
            product.Id = _nextId++;
            product.CreatedDate = DateTime.Now;
            _products.Add(product);
            return product;
        }

        public Product? UpdateProduct(int id, Product product)
        {
            var existProduct = GetProductById(id);
            if (existProduct == null) return null;

            existProduct.Name = product.Name;
            existProduct.Description = product.Description;
            existProduct.Price = product.Price;
            existProduct.Quantity = product.Quantity;
            existProduct.Category = product.Category;
            if (!string.IsNullOrEmpty(product.ImagePath))
                existProduct.ImagePath = product.ImagePath;

            return existProduct;
        }

        public bool DeleteProduct(int id)
        {
            var product = GetProductById(id);
            if (product == null) return false;
            _products.Remove(product);
            return true;
        }
    }
}