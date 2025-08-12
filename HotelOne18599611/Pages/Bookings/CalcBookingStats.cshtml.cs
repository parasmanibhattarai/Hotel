using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HotelOne18599611.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HotelOne18599611.Pages.Bookings
{
    public class CalcBookingStatsModel : PageModel
    {
        private readonly HotelOne18599611.Data.ApplicationDbContext _context;

        public CalcBookingStatsModel(HotelOne18599611.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        // For passing the results to the Content file
        public IList<BookingStatistics> BookingStats { get; set; }
        public async Task<IActionResult> OnGetAsync()


        {
            // divide the booking into groups by roomid
            var BookingsGroups = _context.Booking.GroupBy(m => m.RoomID);

            // for each group, get its genre value and the number of movies in this group
            BookingStats = await BookingsGroups.Select(g => new BookingStatistics { Roomid = g.Key, numBookings = g.Count() }).ToListAsync();

            return Page();
        }
        /*
        public void OnGet()
        {
        }
        */
    }
}
