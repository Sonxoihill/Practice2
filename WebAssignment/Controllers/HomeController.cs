using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebAssignment.Models;

namespace WebAssignment.Controllers
{
    public class HomeController : Controller
    {
        
        public IActionResult Index()
        {
            var products = new List<Product>()
            {
                new Product {Id=1, Name="Nồi cơm điện Nagakawa NAG0102", Image="/images/nagakawa.jpg"},
                new Product {Id=2, Name="Nồi cơm điện Nagakawa NAG0102", Image="/images/nagakawa.jpg"},
                new Product {Id=3, Name="Nồi cơm điện Nagakawa NAG0102", Image="/images/nagakawa.jpg"}
            };
            return View(products);
        }
    }
}
