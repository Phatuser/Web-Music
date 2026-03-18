using Microsoft.EntityFrameworkCore;

namespace Web_Music.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<MusicEvent> MusicEvents { get; set; }
    }
}