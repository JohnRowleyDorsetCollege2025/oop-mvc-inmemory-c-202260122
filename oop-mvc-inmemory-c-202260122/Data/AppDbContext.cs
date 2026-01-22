using Microsoft.EntityFrameworkCore;
using oop_mvc_inmemory_c_202260122.Models;

namespace oop_mvc_inmemory_c_202260122.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Movie> Movies => Set<Movie>();
    }
}
