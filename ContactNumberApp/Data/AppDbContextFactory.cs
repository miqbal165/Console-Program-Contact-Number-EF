using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ContactNumberApp.Data;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        DbContextOptionsBuilder<AppDbContext> optionsBuilder =
            new();

        optionsBuilder.UseSqlite(
            DatabaseConfiguration.ConnectionString);

        return new AppDbContext(optionsBuilder.Options);
    }
}