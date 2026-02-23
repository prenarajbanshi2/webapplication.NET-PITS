using Microsoft.AspNetCore.Mvc;
using userform.Models;

namespace userform.Controllers
{
    public class UserController : Controller
    {

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }


        // Handle form submit
        [HttpPost]
        public IActionResult Index(UserModel model)
        {
            if (ModelState.IsValid)
            {
                // Redirect to Success page and pass user's name
                return RedirectToAction("Index", "Dashboard", new { name = model.Name });
            }

            // If validation fails, reload the form
            return View(model);
        }

    }
}