using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;

namespace MyMvcApp.Controllers
{
    public class UsersController : Controller
    {
        [HttpGet]
        public IActionResult Create()
        {
            return View(new UserInputModel());
        }

        [HttpPost]
        public IActionResult Create(UserInputModel input)
        {
            // Server-side validation
            if (!ModelState.IsValid)
                return View(input);

            var display = MapToDisplay(input);
            return View("Details", display);
        }

        // Mapping: input model -> display model
        private static UserDisplayModel MapToDisplay(UserInputModel input)
        {
            return new UserDisplayModel
            {
                FullName = $"{input.FirstName} {input.LastName}",
                Email = input.Email,
                Course = input.Course
            };
        }
    }
}