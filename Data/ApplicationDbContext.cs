using CrudApp.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrudApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        protected ApplicationDbContext()
        {
        }

        public DbSet<Employee> Employees { get; set; }
    }
}
