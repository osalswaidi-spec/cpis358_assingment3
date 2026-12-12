
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OctoDrivesWeg.Models;
using System.Diagnostics;

namespace OctoDrivesWeg.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public HomeController(
            ILogger<HomeController> logger,
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager)
        {
            _logger = logger;
            _userManager = userManager;
            _signInManager = signInManager;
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

            Response.Cookies.Append(
                cookieName, cookieValue, options);
        }

        private void SetSession(string key, string value)
        {
            HttpContext.Session.SetString(key, value);
        }

        private void UpdateUserState()
        {
            if (HttpContext.Session.GetString("id") == null)
            {
                SetSession("id", Guid.NewGuid().ToString());
            }

            string username = "Guest";

            if (User.Identity?.IsAuthenticated == true)
            {
                username = User.Identity.Name ?? "Guest";
            }

            SetSession("username", username);
            SetCookies("VisitorName", username);

            string browser =
                Request.Headers["User-Agent"].ToString();


            SetCookies("BrowserInfo", browser);
        }

        public IActionResult Index()
        {
            UpdateUserState();

            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessLogin(
            string email, string pwd, string? remember)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(pwd))
            {
                ViewBag.Error = "Please enter your email and password.";
                return View("Login");
            }

            var result = await _signInManager.PasswordSignInAsync(
                email.Trim(),
                pwd,
                false,
                lockoutOnFailure: true);

            if (result.Succeeded)
            {
                HttpContext.Session.Clear();

                if (remember == "on")
                {
                    SetCookies("RememberEmail", email.Trim());
                }
                else
                {
                    Response.Cookies.Delete("RememberEmail");
                }

                return RedirectToAction("Index");
            }

            ViewBag.Error = "Invalid email or password.";
            return View("Login");
        }

        public IActionResult Account()
        {
            UpdateUserState();

            ViewBag.sessionId =
                HttpContext.Session.GetString("id");

            ViewBag.sessionUserName =
                HttpContext.Session.GetString("username");

            ViewBag.visitorName =
        HttpContext.Session.GetString("username");

            ViewBag.browserInfo =
                Request.Headers["User-Agent"].ToString();

            return View();
        }

        public IActionResult Signup()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessSignup(
            string fname,
            string lname,
            string email,
            string phone,
            string pwd,
            string pwd2)
        {
            if (string.IsNullOrWhiteSpace(fname) ||
                string.IsNullOrWhiteSpace(lname) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(pwd))
            {
                ViewBag.Error = "Please complete the required fields.";
                return View("Signup");
            }

            if (pwd != pwd2)
            {
                ViewBag.Error = "The two passwords do not match.";
                return View("Signup");
            }

            var user = new IdentityUser
            {
                UserName = email.Trim(),
                Email = email.Trim(),
                PhoneNumber = phone
            };

            var result = await _userManager.CreateAsync(user, pwd);

            if (result.Succeeded)
            {
                return RedirectToAction("Login");
            }

            string errors = "";

            foreach (var error in result.Errors)
            {
                errors += error.Description + " ";
            }

            ViewBag.Error = errors;

            return View("Signup");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            HttpContext.Session.Clear();

            SetCookies("VisitorName", "Guest");

            return RedirectToAction("Index");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}
