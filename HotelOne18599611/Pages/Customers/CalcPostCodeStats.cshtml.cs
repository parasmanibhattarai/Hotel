using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HotelOne18599611.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HotelOne18599611.Pages.Customers
{
    public class CalcPostCodeStatsModel : PageModel
    {
        private readonly HotelOne18599611.Data.ApplicationDbContext _context;

        public CalcPostCodeStatsModel(HotelOne18599611.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        // For passing the results to the Content file
        public IList<PostCodeStatistic> PostCodeStats { get; set; }

        // GET: Movies/CalcGenreStats
        public async Task<IActionResult> OnGetAsync()
        {
            // divide the movies into groups by genre
            var PostCodeGroups = _context.Customer.GroupBy(m => m.Postcode);

            // for each group, get its genre value and the number of movies in this group
            PostCodeStats = await PostCodeGroups.Select(g => new PostCodeStatistic { postCode = g.Key, numofCustomer = g.Count() }).ToListAsync();

            return Page();
        }
        /*
        public void OnGet()
        {
        }
        */
    }
}
