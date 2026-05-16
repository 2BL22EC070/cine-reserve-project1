using Microsoft.EntityFrameworkCore;
using CineReserveAPI.Models;

namespace CineReserveAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<TicketDetail> TicketDetails { get; set; }
    }
}