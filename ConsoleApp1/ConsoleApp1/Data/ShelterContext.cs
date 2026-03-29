using Microsoft.EntityFrameworkCore;
using ConsoleApp1.Models;

namespace ConsoleApp1.Data
{
    public class ShelterContext : DbContext
    {
        public DbSet<Dog> Dogs { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // using a local file-based SQLite database
            optionsBuilder.UseSqlite("Data Source=shelter.db");
        }
    }
}
