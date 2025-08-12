
 using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using HotelOne18599611.Data;
using HotelOne18599611.Models;
using System.Security.Claims;

namespace HotelOne18599611.Pages.Bookings
{
    public class CreateModel : PageModel
    {
        private readonly HotelOne18599611.Data.ApplicationDbContext _context;

        public CreateModel(HotelOne18599611.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
        ViewData["CustomerEmail"] = new SelectList(_context.Customer, "Email", "Email");
        ViewData["RoomID"] = new SelectList(_context.Room, "ID", "ID");
            return Page();
        }

       // [BindProperty]
       // public Booking Booking { get; set; }

        [BindProperty]
        public BookingViewModel BookingInput { get; set; }

        // To protect from overposting attacks, enable the specific properties you want to bind to, for
        // more details, see https://aka.ms/RazorPagesCRUD.

          public async Task<IActionResult> OnPostAsync()
        {
            Booking booking = new Booking();

            if (booking != null && ModelState.IsValid)
            {
                ViewData["SuccessDB"] = "success";
                return Page();
            }
            string _email = User.FindFirst(ClaimTypes.Name).Value;
            // creating an order object for inserting into database

            // Construct this Booking object based on BookingInput
            booking.RoomID = BookingInput.RoomId;
            booking.CheckIn = BookingInput.CheckInDate;
            booking.CheckOut = BookingInput.CheckOutDate;
            booking.CustomerEmail = _email;
            BookingInput.CustomerEmail = _email;
            // retrieve the ordered movie to get its price
            var theRoom = await _context.Room.FindAsync(BookingInput.RoomId) ;
            // calculate the total price of this order
            int dateDifference = (BookingInput.CheckOutDate - BookingInput.CheckInDate).Days;
            booking.Cost = dateDifference*theRoom.Price;

           //order.TotalPrice = OrderInput.TicketCount * theMovie.Price;

            _context.Booking.Add(booking);
            await _context.SaveChangesAsync();
           
            return RedirectToPage("./Index");
        }
    }
}
