using Microsoft.EntityFrameworkCore;
using TaskList.Web.Data.Entities;

namespace TaskList.Web.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        { 
        }

        public DbSet<Entities.Task> Tasks { get; set; }
    }
}
