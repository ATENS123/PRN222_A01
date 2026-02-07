using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartTravelSystem.Models;

namespace SmartTravelSystem.Controllers
{
    public class BookingController : Controller
    {
        private readonly DbtravelCenterContext _context;

        public BookingController(DbtravelCenterContext context)
        {
            _context = context;
        }

        // Show bookings for logged-in customer with optional status filter and sort
        // Default: show pending bookings sorted by BookingDate ascending
        public async Task<IActionResult> MyBookings(string statusFilter = "Pending", bool sortByDateAsc = true)
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            if (customerId == null) return RedirectToAction("Login", "Account");

            var query = _context.Bookings
                .Include(b => b.Trip)
                .Where(b => b.CustomerId == customerId);

            if (!string.IsNullOrEmpty(statusFilter))
            {
                query = query.Where(b => b.Status == statusFilter);
            }

            query = sortByDateAsc ? query.OrderBy(b => b.BookingDate) : query.OrderByDescending(b => b.BookingDate);

            var bookings = await query.ToListAsync();

            ViewBag.StatusFilter = statusFilter;
            ViewBag.SortByDateAsc = sortByDateAsc;

            return View(bookings);
        }

        // Update status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();
            booking.Status = status;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(MyBookings));
        }

        // Create booking
        public async Task<IActionResult> Create(int tripId)
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            if (customerId == null) return RedirectToAction("Login", "Account");

            var trip = await _context.Trips.FindAsync(tripId);
            if (trip == null) return NotFound();

            ViewBag.Trip = trip;
            ViewBag.TripId = tripId;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking booking)
        {
            if (ModelState.IsValid)
            {
                booking.CustomerId = HttpContext.Session.GetInt32("CustomerId")!.Value;
                booking.BookingDate = DateOnly.FromDateTime(DateTime.Now);
                _context.Add(booking);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(MyBookings));
            }
            return View(booking);
        }
    }
}
