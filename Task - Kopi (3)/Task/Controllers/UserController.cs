using Microsoft.AspNetCore.Mvc;

namespace Task.Controllers {
    public class UserController : Controller {
        /* private readonly ApplicationDbContext _db;
        public HomeController(ApplicationDbContext db) {
            _db = db;
        }*/

        public IActionResult Index() {
            /*List<User> objUserList = _db.Users.ToList();*/
            return View();
        }
    }
}
