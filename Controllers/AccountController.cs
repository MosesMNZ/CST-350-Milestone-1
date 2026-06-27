using CST_350_Milestone.Models;
using Microsoft.AspNetCore.Mvc;
using BCrypt.Net;

namespace CST_350_Milestone.Controllers
{
    public class AccountController : Controller
    {
        private readonly string _connStr;

        public AccountController(IConfiguration config)
        {
            _connStr = config.GetConnectionString("DefaultConnection");
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterModel model)
        {
            if (ModelState.IsValid)
            {
                UserModel user = new UserModel
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Sex = model.Sex,
                    Age = model.Age,
                    State = model.State,
                    Email = model.Email,
                    Username = model.Username,
                };
                user.SetPassword(model.Password);

                UserDAO dao = new UserDAO(_connStr);
                dao.AddUser(user);

                return RedirectToAction("RegistrationSuccess");
            }

            return View(model);
        }

        public IActionResult RegistrationSuccess()
        {
            return View();
        }

        public IActionResult RegistrationError()
        {
            ViewBag.ErrorMessage = TempData["ErrorMessage"] ?? "An error occurred during registration.";
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginModel model)
        {
            if (ModelState.IsValid)
            {
                UserDAO dao = new UserDAO(_connStr);

                UserModel user = dao.GetUser(model.Username, model.Password);

                if (user != null)
                {
                    HttpContext.Session.SetString("User", user.Username);

                    return RedirectToAction("LoginSuccess");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid username or password.");
                }
            }
            return View(model);
        }

        public IActionResult LoginSuccess()
        {
            return View();
        }

        public IActionResult LoginError()
        {
            ViewBag.ErrorMessage = TempData["ErrorMessage"] ?? "Invalid login credentials.";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
