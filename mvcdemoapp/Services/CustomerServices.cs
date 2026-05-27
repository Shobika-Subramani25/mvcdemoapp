using mvcdemoapp.Models;

namespace mvcdemoapp.Services
{
    public class CustomerServices : ICustomerServices
    {
        public static readonly List<Customers> data = new List<Customers>()
        {
            new Customers { CustomerId = 1, CustomerName = "John Doe", CustomerEmail = "john123@gmail.com", CustomerPhone = "1234567890", CustomerAddress = "123 Main St, City, Country", CreatedAt = DateTime.Parse("2009-01-12") },
            new Customers { CustomerId = 2, CustomerName = "Jane Smith", CustomerEmail = "smith@gmail.com", CustomerPhone = "9876543210", CustomerAddress = "456 Elm St, City, Country", CreatedAt = DateTime.Parse("2009-01-12") },
            new Customers { CustomerId = 3, CustomerName = "Alice Johnson", CustomerEmail = "alice@gmail.com", CustomerPhone = "5555555555", CustomerAddress = "789 Oak St, City, Country", CreatedAt = DateTime.Parse("2009-01-12") },
            new Customers { CustomerId = 4, CustomerName = "Bob Brown", CustomerEmail = "bob@gmail.com", CustomerPhone = "1111111111", CustomerAddress = "321 Pine St, City, Country", CreatedAt = DateTime.Parse("2009-01-12") },
            new Customers { CustomerId = 5, CustomerName = "Charlie Davis", CustomerEmail = "davis@gmail.com", CustomerPhone = "2222222222", CustomerAddress = "654 Cedar St, City, Country", CreatedAt = DateTime.Parse("2009-01-12") }
        };
        public List<Customers> GetAllCustomers()
        {
            return data.ToList();
        }
        public Customers? GetCustomerById(int id)
        {
            return data.FirstOrDefault(c => c.CustomerId == id);
        }
        public void AddCustomer(Customers customer)
        {
            customer.CustomerId = data.Max(c => c.CustomerId) + 1;
            data.Add(customer);
        }
        public void UpdateCustomer(Customers customer)
        {
            var existingCustomer = data.FirstOrDefault(c => c.CustomerId == customer.CustomerId);
            if (existingCustomer != null)
            {
                existingCustomer.CustomerName = customer.CustomerName;
                existingCustomer.CustomerEmail = customer.CustomerEmail;
                existingCustomer.CustomerPhone = customer.CustomerPhone;
                existingCustomer.CustomerAddress = customer.CustomerAddress;
                existingCustomer.CreatedAt = customer.CreatedAt;
            }
        }
        public void DeleteCustomer(int id)
        {
            var delCustomer = data.FirstOrDefault(c => c.CustomerId == id);
            if (delCustomer != null)
            {
                data.Remove(delCustomer);
            }
        }
    }
}
