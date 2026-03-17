using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EventbaseWebsite.Models;
using EventbaseWebsite.Data;
using Microsoft.EntityFrameworkCore;

namespace EventbaseWebsite.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var dashboardViewModel = new DashboardViewModel
            {
                TotalVenues = await _context.Venues.CountAsync(),
                TotalEvents = await _context.Events.CountAsync(),
                TotalBookings = await _context.Bookings.CountAsync(),

                RecentVenues = await _context.Venues
                    .OrderByDescending(v => v.VenueId)
                    .Take(3)
                    .ToListAsync(),

                UpcomingEvents = await _context.Events
                    .Include(e => e.Venue)
                    .Where(e => e.EventDate > DateTime.Now)
                    .OrderBy(e => e.EventDate)
                    .Take(5)
                    .ToListAsync(),

                RecentBookings = await _context.Bookings
                    .Include(b => b.Event)
                    .Include(b => b.Venue)
                    .OrderByDescending(b => b.BookingId)
                    .Take(5)
                    .ToListAsync()
            };

            return View(dashboardViewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    public class DashboardViewModel
    {
        public int TotalVenues { get; set; }
        public int TotalEvents { get; set; }
        public int TotalBookings { get; set; }
        public List<Venue> RecentVenues { get; set; } = new();
        public List<Event> UpcomingEvents { get; set; } = new();
        public List<Booking> RecentBookings { get; set; } = new();
    }

    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}