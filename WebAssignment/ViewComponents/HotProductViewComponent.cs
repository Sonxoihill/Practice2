using Microsoft.AspNetCore.Mvc;
using WebAssignment.Models;


namespace WebAssignment.ViewComponents
{
    public class HotProductViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var hotProducts = new List<Product>()
            {
                new Product {Id=4, Name="Nồi cơm điện cao tần Nagakawa NAG0102", Image="/images/nagakawa.jpg"},
                new Product {Id=5, Name="Nồi cơm điện cao tần Nagakawa NAG0102", Image="/images/nagakawa.jpg"},
                new Product {Id=6, Name="Nồi cơm điện cao tần Nagakawa NAG0102", Image="/images/nagakawa.jpg"}
            };
            return View(hotProducts);
        }
    }
}
