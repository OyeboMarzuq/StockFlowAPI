using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace StockFlowAPI.Persistence.Context
{
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

            optionsBuilder.UseNpgsql("Host=dpg-d4usp6muk2gs7392hbe0-a.oregon-postgres.render.com;Port=5432;Database=stockflowapi;Username=stockflowapi_user;Password=6LlQ0a2UAV6BH7fuGk2m78Bfg6Oj7HHE");

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}
