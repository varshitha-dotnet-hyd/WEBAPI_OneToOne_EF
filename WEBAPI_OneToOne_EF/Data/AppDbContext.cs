using Microsoft.EntityFrameworkCore;
using WEBAPI_OneToOne_EF.Models;

namespace WEBAPI_OneToOne_EF.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Person> Persons { get; set; }
        public DbSet<Passport> Passports { get; set; }
    }
}
