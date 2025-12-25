using Microsoft.AspNetCore.Mvc;
using GuestBook.Models;
using Microsoft.EntityFrameworkCore;

namespace GuestBook.Controllers
{
    public class HomeController : Controller
    {
        private readonly GuestBookContext _context;

        public HomeController(GuestBookContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var messages = _context.Messages
                .Include(m => m.User)
                .OrderByDescending(m => m.MessageDate)
                .ToList();

            string? userName = HttpContext.Session.GetString("UserName");
            int? userId = HttpContext.Session.GetInt32("UserId");

            ViewBag.UserName = userName;
            ViewBag.UserId = userId;
            ViewBag.IsGuest = HttpContext.Session.GetString("IsGuest") == "true";

            return View(messages);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddMessage(AddMessageViewModel model)
        {
            if (ModelState.IsValid)
            {
                int? userId = HttpContext.Session.GetInt32("UserId");
                
                if (userId == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                var message = new Message
                {
                    IdUser = userId.Value,
                    MessageText = model.MessageText,
                    MessageDate = DateTime.Now
                };

                _context.Messages.Add(message);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            var messages = _context.Messages
                .Include(m => m.User)
                .OrderByDescending(m => m.MessageDate)
                .ToList();

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserId = HttpContext.Session.GetInt32("UserId");

            return View("Index", messages);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}
