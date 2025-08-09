using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToplantiTakip.Data;
using ToplantiTakip.Models;

namespace ToplantiTakip.Controllers
{
    public class EventController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Register(int eventId)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (!int.TryParse(userIdStr, out int userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var alreadyRegistered = _context.EventRegistrations.Any(er => er.EventId == eventId && er.UserId == userId);
            if (!alreadyRegistered)
            {
                _context.EventRegistrations.Add(new EventRegistration { EventId = eventId, UserId = userId });
                _context.SaveChanges();
            }
            return RedirectToAction("UserEventList");
        }

        [HttpPost]
        public IActionResult Unregister(int eventId)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (!int.TryParse(userIdStr, out int userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var registration = _context.EventRegistrations.FirstOrDefault(er => er.EventId == eventId && er.UserId == userId);
            if (registration != null)
            {
                _context.EventRegistrations.Remove(registration);
                _context.SaveChanges();
            }
            return RedirectToAction("UserEventList");
        }

        // Kullanıcıların göreceği etkinlik listesini dönen GET metodu
        [HttpGet]
        public IActionResult UserEventList()
        {
            var events = _context.Events
                .Include(e => e.EventRegistrations)
                .ThenInclude(er => er.User)
                .ToList();

            var userIdStr = HttpContext.Session.GetString("UserId");
            int.TryParse(userIdStr, out int currentUserId);
            ViewBag.CurrentUserId = currentUserId;

            return View(events);
        }
    }
}
