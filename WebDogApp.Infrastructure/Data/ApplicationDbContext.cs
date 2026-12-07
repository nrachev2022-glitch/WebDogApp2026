using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebDogApp.Infrastructure.Data.Domain;

namespace WebDogApp.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Breed> Breeds { get; set; } = null!;
        public DbSet<Dog> Dogs { get; set; } = null!;
    }
}