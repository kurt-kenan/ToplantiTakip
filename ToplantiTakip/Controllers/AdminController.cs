using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ToplantiTakip.Data;
using ToplantiTakip.Models;

namespace ToplantiTakip.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public AdminController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: /Admin/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Admin/Login
        [HttpPost]
        public IActionResult Login(Admin admin)
        {
            if (ModelState.IsValid)
            {
                var existingAdmin = _context.Admins
                    .FirstOrDefault(a => a.Username == admin.Username && a.Password == admin.Password);

                if (existingAdmin != null)
                {
                    // Session'a admin adı kaydet
                    HttpContext.Session.SetString("AdminUsername", existingAdmin.Username);

                    return RedirectToAction("CreateEvent");
                }

                ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
            }

            return View(admin);
        }

        // GET: /Admin/CreateEvent
        public IActionResult CreateEvent()
        {
            return View();
        }

        // POST: /Admin/CreateEvent
        [HttpPost]
        public async Task<IActionResult> CreateEvent(Event model, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var uniqueFileName = System.Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(fileStream);
                    }

                    model.ImageUrl = "/uploads/" + uniqueFileName;
                }

                _context.Events.Add(model);
                await _context.SaveChangesAsync();

                return RedirectToAction("EventList");
            }
            return View(model);
        }

        // GET: /Admin/EventList
        public IActionResult EventList()
        {
            var events = _context.Events
                .Include(e => e.EventRegistrations)
                .ThenInclude(er => er.User)
                .ToList();

            return View(events);
        }

        // POST: /Admin/RemoveParticipant
        [HttpPost]
        public IActionResult RemoveParticipant(int eventId, int userId)
        {
            var registration = _context.EventRegistrations
                .FirstOrDefault(er => er.EventId == eventId && er.UserId == userId);

            if (registration != null)
            {
                _context.EventRegistrations.Remove(registration);
                _context.SaveChanges();
            }
            return RedirectToAction("EventList");
        }

        // GET: /Admin/EditEvent/5
        public IActionResult EditEvent(int id)
        {
            var ev = _context.Events.FirstOrDefault(e => e.Id == id);
            if (ev == null)
            {
                return NotFound();
            }

            return View(ev);
        }

        // POST: /Admin/EditEvent
        [HttpPost]
        public IActionResult EditEvent(Event updatedEvent)
        {
            if (ModelState.IsValid)
            {
                _context.Events.Update(updatedEvent);
                _context.SaveChanges();
                return RedirectToAction("EventList");
            }

            return View(updatedEvent);
        }

        // POST: /Admin/DeleteEvent/5
        [HttpPost]
        public IActionResult DeleteEvent(int id)
        {
            var ev = _context.Events.Find(id);
            if (ev != null)
            {
                _context.Events.Remove(ev);
                _context.SaveChanges();
            }
            return RedirectToAction("EventList");
        }

        // GET: /Admin/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("AdminUsername");
            return RedirectToAction("Login");
        }

        // GET: /Admin/UserList
        public IActionResult UserList()
        {
            var users = _context.Users.ToList();
            return View("den", users);
        }

        // POST: /Admin/DeleteUser/5
        [HttpPost]
        public IActionResult DeleteUser(int id)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }

            return RedirectToAction("UserList");
        }
    }
}
