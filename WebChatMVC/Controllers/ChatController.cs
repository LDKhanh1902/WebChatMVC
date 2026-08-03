using Microsoft.AspNetCore.Mvc;
using WebChatMVC.Models;

namespace WebChatMVC.Controllers
{
    public class ChatController : Controller
    {
        // Seed 2 accounts: A and B
        private static readonly List<User> _users = new List<User>
        {
            new User { Username = "A", Password = "a123" },
            new User { Username = "B", Password = "b123" }
        };

        private const string SessionKey = "Username";

        [HttpGet]
        public IActionResult Login()
        {
            // If already logged in, go straight to chat
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionKey)))
                return RedirectToAction("Index");

            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            username = username?.Trim() ?? "";

            var user = _users.FirstOrDefault(u =>
                string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase)
                && u.Password == password);

            if (user == null)
            {
                ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu!";
                return View();
            }

            HttpContext.Session.SetString(SessionKey, user.Username);
            return RedirectToAction("Index");
        }

        public IActionResult Index()
        {
            var username = HttpContext.Session.GetString(SessionKey);
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login");

            ViewBag.Username = username;
            return View();
        }

        [HttpGet]
        public IActionResult History()
        {
            var username = HttpContext.Session.GetString(SessionKey);
            if (string.IsNullOrEmpty(username))
                return Unauthorized();

            return Json(ChatStore.GetAll());
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Remove(SessionKey);
            return RedirectToAction("Login");
        }
    }
}
