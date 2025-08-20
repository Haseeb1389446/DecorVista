using DecorVista.Models.Enums;
using DecorVista.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DecorVista.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AppointmentController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public IActionResult Index(string status = null)
        {

            var role = HttpContext.Session.GetString("role");
            var userIdStr = HttpContext.Session.GetString("mysession");
            if (string.IsNullOrEmpty(role) || string.IsNullOrEmpty(userIdStr))
                return RedirectToAction("Login", "Home");

            int userId = int.Parse(userIdStr);


            IQueryable<Appointment> query = _context.tbl_appointments
                .Include(a => a.Client)
                .Include(a => a.Designer);


            if (role.Equals("Designer", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(a => a.DesignerId == userId);
            }



            if (!string.IsNullOrWhiteSpace(status) &&
                Enum.TryParse<AppointmentStatus>(status, out var st))
            {
                query = query.Where(a => a.Status == st);
                ViewBag.SelectedStatus = st.ToString();
            }

            var data = query.OrderByDescending(a => a.AppointmentDate).ToList();
            return View(data);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int id, AppointmentStatus status)
        {
            var role = HttpContext.Session.GetString("role");
            var userIdStr = HttpContext.Session.GetString("mysession");
            if (string.IsNullOrEmpty(role) || string.IsNullOrEmpty(userIdStr))
                return RedirectToAction("Login", "Home");

            int userId = int.Parse(userIdStr);

            var appt = _context.tbl_appointments.FirstOrDefault(a => a.AppointmentId == id);
            if (appt == null) return NotFound();


            if (role.Equals("Designer", StringComparison.OrdinalIgnoreCase) &&
                appt.DesignerId != userId)
            {
                return Forbid();
            }

            appt.Status = status;
            _context.SaveChanges();

            TempData["success"] = "Appointment status updated.";
            return RedirectToAction(nameof(Index));
        }
    }
}
