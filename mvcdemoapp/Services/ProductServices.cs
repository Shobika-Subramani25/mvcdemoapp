using mvcdemoapp.Models;
namespace mvcdemoapp.Services
{
    public class ProductServices : IProductServices
    {
        private static readonly List<Products> data = new List<Products>()
        {
            new Products{ProductId= 101, ProductName="Laptop",ProductDescription="Laptop",ProductCategory="Electronics",ProductPrice=90000,IsAvailable=true},
            new Products{ProductId= 102, ProductName="Smart Phome",ProductDescription="Phone",ProductCategory="Electronics",ProductPrice=9000,IsAvailable=true},
            new Products{ProductId= 103, ProductName="HeadPhones",ProductDescription="HeadPhones",ProductCategory="Accessories",ProductPrice=800,IsAvailable=true},
            new Products{ProductId= 104, ProductName="Desktop",ProductDescription="Desktop",ProductCategory="Electronics",ProductPrice=7000, IsAvailable = true},
            new Products{ProductId= 105, ProductName="Mouse",ProductDescription="Mouse",ProductCategory="Accessories",ProductPrice=250, IsAvailable = true}
        };

        public List<Products> GetAllProducts()
        {
            return data.ToList();
        }
        public Products? GetProductById(int id)
        {
            return data.FirstOrDefault(p => p.ProductId == id);
        }

        public void AddProduct(Products product)
        {
            product.ProductId = data.Max(p => p.ProductId) + 1;
            data.Add(product);
        }
        public void UpdateProduct(Products product)
        {
            var existingProduct = data.FirstOrDefault(p => p.ProductId == product.ProductId);
            if (existingProduct != null)
            {
                existingProduct.ProductName = product.ProductName;
                existingProduct.ProductDescription = product.ProductDescription;
                existingProduct.ProductCategory = product.ProductCategory;
                existingProduct.ProductPrice = product.ProductPrice;
                existingProduct.IsAvailable = product.IsAvailable;
            }
        }

        public void DeleteProduct(int id)
        {
            var delProduct = data.FirstOrDefault(p => p.ProductId == id);
            if (delProduct != null)
            {
                data.Remove(delProduct);
            }
        }
    }
}