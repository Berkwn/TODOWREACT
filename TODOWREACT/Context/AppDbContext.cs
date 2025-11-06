using Microsoft.EntityFrameworkCore;
using TODOWREACT.Models;

namespace TODOWREACT.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Todo> Todos { get; set; }
        public DbSet<User> Users { get; set; }
    }

}
