using LuxeNail_Spa.Data;
using LuxeNail_Spa.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LuxeNail_Spa.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public HomeController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Services()
        {
            return View();
        }

        // CONTACT

        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Contact(Contact contact)
        {
            await dbContext.Contacts.AddAsync(contact);

            await dbContext.SaveChangesAsync();

            TempData["Message"] =
                "Your inquiry has been submitted successfully.";

            return RedirectToAction("Contact");
        }

        // FEEDBACK

        [HttpGet]
        public IActionResult Feedback()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Feedback(Feedback feedback)
        {
            await dbContext.Feedbacks.AddAsync(feedback);

            await dbContext.SaveChangesAsync();

            TempData["FeedbackMessage"] =
                "Thank you for your feedback!";

            return RedirectToAction("Feedback");
        }
    }
}