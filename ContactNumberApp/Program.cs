using ContactNumberApp.Data;
using ContactNumberApp.Services.Implementation;
using ContactNumberApp.Services.Interfaces;
using ContactNumberApp.UI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ContactNumberApp;

internal static class Program
{
    private static async Task Main()
    {
        ServiceCollection services = new();

        services.AddDbContextFactory<AppDbContext>(options =>
        {
            options.UseSqlite("Data Source=contacts.db");
        });

        services.AddTransient<IContactService, ContactService>();
        services.AddTransient<IContactCategoryService, ContactCategoryService>();
        services.AddTransient<ConsoleApplication>();

        await using ServiceProvider serviceProvider =
            services.BuildServiceProvider();

        await ApplyMigrationAsync(serviceProvider);

        ConsoleApplication application =
            serviceProvider.GetRequiredService<
                ConsoleApplication>();

        await application.RunAsync();
    }

    private static async Task ApplyMigrationAsync(
        IServiceProvider serviceProvider)
    {
        IDbContextFactory<AppDbContext> contextFactory =
            serviceProvider.GetRequiredService<
                IDbContextFactory<AppDbContext>>();

        await using AppDbContext dbContext =
            await contextFactory.CreateDbContextAsync();

        await dbContext.Database.MigrateAsync();
    }
}