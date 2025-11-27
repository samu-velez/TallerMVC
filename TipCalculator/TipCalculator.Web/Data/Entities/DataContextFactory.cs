using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TipCalculator.Web.Data
{
    // Esta clase le dice a EF cómo crear el DataContext cuando no hay un entorno de ejecución
    public class DataContextFactory : IDesignTimeDbContextFactory<DataContext>
    {
        public DataContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<DataContext>();

            optionsBuilder.UseSqlServer("server=localhost;Database=TipCalculator2025;Trusted_Connection=True;encrypt=false;");

            return new DataContext(optionsBuilder.Options);
        }
    }
}