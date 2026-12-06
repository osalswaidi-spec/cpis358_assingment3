using Microsoft.AspNetCore.Mvc;
using OctoDrivesWeg.Models;
using System.Diagnostics;

namespace OctoDrivesWeg.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        private void SetCookies(string cookieName, string cookieValue)
        {
            CookieOptions options = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(15),
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict
            };

            Response.Cookies.Append(cookieName, cookieValue, options);
        }

        private void SetSession(string key, string value)
        {
            HttpContext.Session.SetString(key, value);
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("id") == null)
            {
                SetSession("id", Guid.NewGuid().ToString());
            }

            SetSession("username", "Guest");

            SetCookies("VisitorName", "Guest");

            string browser = Request.Headers["User-Agent"].ToString();
            SetCookies("BrowserInfo", browser);

            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ProcessLogin(string email, string? remember)
        {
            if (remember == "on")
            {
                SetCookies("RememberEmail", email);
            }
            else
            {
                Response.Cookies.Delete("RememberEmail");
            }

            return RedirectToAction("Account");
        }

        public IActionResult Account()
        {
            ViewBag.sessionId = HttpContext.Session.GetString("id");
            ViewBag.sessionUserName = HttpContext.Session.GetString("username");

            return View();
        }

        public IActionResult Signup()
        {
            return View();
        }

        [HttpPost]
        public string ProcessSignup(string fname, string lname, string email)
        {
            return "The data you submit is First name: " + fname + ", Last name: " + lname + ", Email: " + email;
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
