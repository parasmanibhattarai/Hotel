using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using HotelOne18599611.Models;

namespace HotelOne18599611.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        internal object bookings;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<HotelOne18599611.Models.Customer> Customer { get; set; }
        public DbSet<HotelOne18599611.Models.Room> Room { get; set; }
        public DbSet<HotelOne18599611.Models.Booking> Booking { get; set; }
    }
}
