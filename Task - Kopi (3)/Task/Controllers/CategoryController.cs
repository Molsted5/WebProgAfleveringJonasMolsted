using Microsoft.AspNetCore.Mvc;

namespace Task.Controllers {
    public class CategoryController : Controller {
        public IActionResult Index() {
            return View();
        }
    }
}
