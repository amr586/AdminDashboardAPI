
using Microsoft.EntityFrameworkCore;
using AdminDashboardAPI.Models;

namespace AdminDashboardAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
        public DbSet<Record> Records { get; set; }
    }
}
