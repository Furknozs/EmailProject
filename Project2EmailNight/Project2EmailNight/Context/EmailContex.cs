using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Project2EmailNight.Entities;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace Project2EmailNight.Context
{
    public class EmailContex:IdentityDbContext<AppUser>
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=DESKTOP-S34TN9L; Initial catalog =Project2EmailNightDb; integrated security = true");

        }

        public DbSet<Message> Messages { get; set; }
    }
}
