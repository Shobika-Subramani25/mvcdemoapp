using Microsoft.AspNetCore.Mvc;
using mvcdemoapp.Models;
using mvcdemoapp.Services;
namespace mvcdemoapp.Controllers
{
    public class CustomersController : Controller
    {
        private readonly ICustomerServices _services;
        public CustomersController(ICustomerServices services)
        {
            _services = services;
        }
        public IActionResult Index()
        {
            var customers = _services.GetAllCustomers();
            return View(customers);
        }
        public IActionResult Details(int id)
        {
            var customer = _services.GetCustomerById(id);
            if (customer != null)
            {
                return View(customer);
            }
            return NotFound();
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Customers customer)
        {
            if (ModelState.IsValid)
            {
                _services.AddCustomer(customer);
                return RedirectToAction("Index");
            }
            return View(customer);
        }
        public IActionResult Edit(int id)
        {
            var customer = _services.GetCustomerById(id);
            if (customer == null)
            {
                return NotFound();
            }
            return View(customer);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Customers customer)
        {
            if (ModelState.IsValid)
            {
                _services.UpdateCustomer(customer);
                return RedirectToAction("Index");
            }
            return View(customer);
        }
        public IActionResult Delete(int id)
        {
            var customer = _services.GetCustomerById(id);
            if (customer == null)
            {
                return NotFound();
            }
            return View(customer);
        }
            [HttpPost, ActionName("Delete")]
            [ValidateAntiForgeryToken]
            public IActionResult DeleteConfirmed(int id)
            {
                _services.DeleteCustomer(id);
                return RedirectToAction("Index");
            }

        }
    }