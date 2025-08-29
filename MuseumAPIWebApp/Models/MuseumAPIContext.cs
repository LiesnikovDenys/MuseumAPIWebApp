using Microsoft.EntityFrameworkCore;

namespace MuseumAPIWebApp.Models
{
    public class MuseumAPIContext:DbContext
    {
        public virtual DbSet<Dinosaur> Dinosaurs { get; set; } = null!;
        public virtual DbSet<Exhibition> Exhibitions { get; set; } = null!;
        public virtual DbSet<Hall> Halls { get; set; } = null!;
        public virtual DbSet<Ticket> Tickets { get; set; } = null!;
        public virtual DbSet<Worker> Workers { get; set; } = null!;

        public MuseumAPIContext(DbContextOptions<MuseumAPIContext> options)
           : base(options)
        {
            Database.EnsureCreated();
        }

    }
}
