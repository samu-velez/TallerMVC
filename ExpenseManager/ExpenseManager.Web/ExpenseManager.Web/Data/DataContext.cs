using Microsoft.EntityFrameworkCore;
using ExpenseManager.Web.Data.Entities;

namespace ExpenseManager.Web.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Expense> Expenses { get; set; }
    }
}