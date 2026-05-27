using mvcdemoapp.Models;

namespace mvcdemoapp.Services
{
    public interface ICustomerServices
    {
        public List<Customers> GetAllCustomers();
        public Customers? GetCustomerById(int id);
        void AddCustomer(Customers customer);
        void UpdateCustomer(Customers customer);
        void DeleteCustomer(int id);
    }
}
