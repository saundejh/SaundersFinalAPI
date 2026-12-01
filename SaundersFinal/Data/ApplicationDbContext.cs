using Microsoft.EntityFrameworkCore;
using SaundersFinal.Models;

namespace SaundersFinal.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<StudentProfile> StudentProfiles { get; set; }

        public DbSet<Hobby> Hobbies { get; set; }
    }
}