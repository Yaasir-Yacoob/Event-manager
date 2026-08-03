using Microsoft.EntityFrameworkCore;
using CampusBuzz.Models;

namespace CampusBuzz.Data

{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Event> Events { get; set; }
    
       protected override void OnModelCreating(ModelBuilder modelBuilder) //Data seeding for the events table
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Event>().HasData(
                new Event { ID = 1, EventTitle = "Tech Workshop", EventLocation = "Lab A", EventPrice = 50 },
                new Event { ID = 2, EventTitle = "Music Festival", EventLocation = "Main Hall", EventPrice = 120 },
                new Event { ID = 3, EventTitle = "Startup Pitch", EventLocation = "Auditorium", EventPrice = 0 }
            );
        }
    }
}
