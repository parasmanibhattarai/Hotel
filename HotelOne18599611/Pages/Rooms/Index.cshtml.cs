using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using HotelOne18599611.Data;
using HotelOne18599611.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using Microsoft.Data.Sqlite;

namespace HotelOne18599611.Pages.Rooms
{
    public class IndexModel : PageModel
    {
        private readonly HotelOne18599611.Data.ApplicationDbContext _context;

        public IndexModel(HotelOne18599611.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        // need 'using <ProjectName>.Models'
        public RBviewModel book { get; set; }

        public IList<Room> Room { get;set; }

        public IList<Booking> Booking { get; set; }

        [BindProperty(SupportsGet = true)]
         public string numBeds { get; set; }

        [BindProperty(SupportsGet = true)]
       
        [DataType(DataType.Date)]
        public DateTime checkinDate { get; set; }

        [BindProperty(SupportsGet = true)]
   
        [DataType(DataType.Date)]
        public DateTime checkoutDate { get; set; }


        public async Task OnGetAsync()

        {
            List<SelectListItem> bedList = new List<SelectListItem>();
            bedList.Add(new SelectListItem { Text = "1", Value = "1" });
            bedList.Add(new SelectListItem { Text = "2", Value = "2" });
            bedList.Add(new SelectListItem { Text = "3", Value = "3" });
            ViewData["BedCount"] = (IEnumerable<SelectListItem>)bedList;


          var rooms = (IQueryable<Room>)_context.Room;

          var checkBooking = (IQueryable<Booking>)_context.Booking;

            if (!String.IsNullOrEmpty("numBeds"))
            {
                rooms = rooms.Where(s => s.BedCount.Contains(numBeds));

                checkBooking = checkBooking.Where(s => s.CheckIn <= checkinDate || s.CheckOut <= checkinDate);

                List<int> roomIds = (List<int>)checkBooking.Select(a => a.RoomID);

                String query = "Select * From Room Where RoomID=@roomid";

                var parameter = new SqliteParameter("@roomid", roomIds);


            }
            
            Room = await rooms.ToListAsync();



        }

       
    }
}
