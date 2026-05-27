using mvcdemoapp.Models;

namespace mvcdemoapp.Services
{
    public interface IProductServices
    {
        public List<Products> GetAllProducts();
        public Products? GetProductById(int id);

        void AddProduct(Products product);
        void UpdateProduct(Products product);
        void DeleteProduct(int id);
    }
}