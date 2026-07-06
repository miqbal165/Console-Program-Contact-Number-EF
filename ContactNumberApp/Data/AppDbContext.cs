using ContactNumberApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ContactNumberApp.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<ContactCategory> ContactCategories => Set<ContactCategory>();
    public DbSet<Contact> Contacts => Set<Contact>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureContactCategory(modelBuilder);
        ConfigureContact(modelBuilder);
    }

    private static void ConfigureContactCategory(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ContactCategory>(entity =>
        {
            entity.ToTable("ContactCategories");
            entity.HasKey(category => category.Id);
            entity.Property(category => category.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(category => category.Name)
                .IsUnique();
        });
    }

    private static void ConfigureContact(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Contact>(entity =>
        {
            entity.ToTable("Contacts");
            
            entity.HasKey(contact => contact.Id);
            
            entity.Property(contact => contact.Name)
                .IsRequired()
                .HasMaxLength(100);
            
            entity.Property(contact => contact.PhoneNumber)
                .IsRequired()
                .HasMaxLength(15);
            
            entity.Property(contact => contact.Email)
                .IsRequired()
                .HasMaxLength(100);
            
            entity.HasIndex(contact => contact.PhoneNumber)
                .IsUnique();

            entity.HasOne(contact => contact.ContactCategory)
                .WithMany(category => category.Contacts)
                .HasForeignKey(contact => contact.ContactCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}