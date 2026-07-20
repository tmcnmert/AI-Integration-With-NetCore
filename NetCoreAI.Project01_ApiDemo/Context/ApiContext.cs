using Microsoft.EntityFrameworkCore;

namespace NetCoreAI.Project01_ApiDemo.Context
{
    public class ApiContext : DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=Mert;initial catalog=ApiAIDb;integrated security=true;trust server certificate=true");
        }

        public DbSet<Entities.Customer> Customers { get; set; }
    }
}
