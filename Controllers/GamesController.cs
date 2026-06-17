using Microsoft.AspNetCore.Mvc;

namespace CST_350_Milestone.Controllers
{
    public class GamesController : Controller
    {
        public IActionResult StartGame()
        {
            // Check if user is authenticated via session
            var userAuthenticated = HttpContext.Session.GetString("UserAuthenticated");
            
            if (string.IsNullOrEmpty(userAuthenticated) || userAuthenticated != "true")
            {
                // Redirect to login if not authenticated
                return RedirectToAction("Login", "Account");
            }

            return View();
        }
    }
}
