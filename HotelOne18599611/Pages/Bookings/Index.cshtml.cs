using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using HotelOne18599611.Data;
using HotelOne18599611.Models;
using System.Security.Claims;
using Microsoft.Data.Sqlite;

namespace HotelOne18599611.Pages.Bookings
{
    public class IndexModel : PageModel
    {
        private readonly HotelOne18599611.Data.ApplicationDbContext _context;

        public IndexModel(HotelOne18599611.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Booking> Booking { get; set; }

       
        public async Task<IActionResult> OnGetAsync(string sortBooking)
        {

            // need to add "using System.Security.Claims;"
            string _email = User.FindFirst(ClaimTypes.Name).Value;

            // The line of code below is replaced by Raw SQL in the subsequent three lines 
            //MovieGoer movieGoer = await _context.MovieGoer.FirstOrDefaultAsync(m => m.Email == _email);

            string query = "SELECT * From Booking Where CustomerEmail = @EmailAddr";
            var parameter1 = new SqliteParameter("@EmailAddr", _email);
            Booking booking = await _context.Booking.FromSqlRaw(query, parameter1).FirstOrDefaultAsync();

           

            if (String.IsNullOrEmpty(sortBooking))
            {
                // When the Index page is loaded for the first time, the sortBooking is empty.
                // By default, the bookings should be displayed in the order of check in date.
                sortBooking = "date_asc";
            }

            // Prepare the query for getting the entire list of movies.
            // Convert the data type from DbSet<Booking> to IQueryable<Booking>
            var bookings = (IQueryable<Booking>)_context.Booking;


            // Sort the movies by specified order
            switch (sortBooking)
            {
                case "date_asc":
                    bookings = bookings.OrderBy(m => m.CheckIn);
                    break;
                case "date_desc":
                    bookings = bookings.OrderByDescending(m => m.CheckIn);
                    break;
                case "cost_asc":
                    bookings = bookings.OrderBy(m => (double)m.Cost);
                    break;
                case "cost_desc":
                    bookings = bookings.OrderByDescending(m => (double)m.Cost);
                    break;
            }

            // Deciding the query string (sortOrder=xxx) to include in the heading links
            // for Date and Cost respectively.
            // They specify the next display order if a heading link is clicked. 
            // Store them in ViewData dictionary to pass them to View.
            ViewData["NextDateOrder"] = sortBooking != "date_asc" ? "date_asc" : "date_desc";

            ViewData["NextCostOrder"] = sortBooking != "cost_asc" ? "cost_asc" : "cost_desc";

            // Access database to execute the query prepared above
            // Assign the returned movie list to the Movie property of this PageModel class
            
            Booking = await bookings.AsNoTracking()
                  .Include(o => o.TheRoom)
                .Include(o => o.TheCustomer).ToListAsync();
            

            return Page();
        }
    }
}
