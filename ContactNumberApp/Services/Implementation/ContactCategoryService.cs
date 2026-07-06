using ContactNumberApp.Common;
using ContactNumberApp.Data;
using ContactNumberApp.Dtos;
using ContactNumberApp.Models;
using ContactNumberApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ContactNumberApp.Services.Implementation;

public class ContactCategoryService(IDbContextFactory<AppDbContext> contextFactory) : IContactCategoryService
{
    public async Task<IReadOnlyList<ContactCategory>> GetAllAsync()
    {
        await using AppDbContext dbContext = await contextFactory.CreateDbContextAsync();

        return await dbContext.ContactCategories
            .AsNoTracking()
            .Include(category => category.Contacts)
            .OrderBy(category => category.Name)
            .ToListAsync();
    }

    public async Task<ContactCategory?> GetByIdAsync(int id)
    {
        await using AppDbContext dbContext = await contextFactory.CreateDbContextAsync();

        return await dbContext.ContactCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(category => category.Id == id);
    }

    public async Task<ServiceResult> CreateAsync(CreateCategoryRequest request)
    {
        string name = request.Name.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            return ServiceResult.Failure("Nama kategori tidak boleh kosong.");
        }

        await using AppDbContext dbContext =
            await contextFactory.CreateDbContextAsync();

        bool categoryExists =
            await dbContext.ContactCategories.AnyAsync(
                category =>
                    category.Name.ToLower() == name.ToLower());

        if (categoryExists)
        {
            return ServiceResult.Failure("Nama kategori sudah digunakan.");
        }

        ContactCategory category = new()
        {
            Name = name
        };

        dbContext.ContactCategories.Add(category);
        await dbContext.SaveChangesAsync();

        return ServiceResult.Success("Kategori berhasil ditambahkan.");
    }

    public async Task<ServiceResult> UpdateAsync(int id, UpdateCategoryRequest request)
    {
        string name = request.Name.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            return ServiceResult.Failure("Nama kategori tidak boleh kosong.");
        }

        await using AppDbContext dbContext = await contextFactory.CreateDbContextAsync();

        ContactCategory? category = await dbContext.ContactCategories.FindAsync(id);

        if (category is null)
        {
            return ServiceResult.Failure("Kategori tidak ditemukan.");
        }

        bool categoryNameExists =
            await dbContext.ContactCategories.AnyAsync(
                otherCategory =>
                    otherCategory.Name.ToLower() == name.ToLower() &&
                    otherCategory.Id != id);

        if (categoryNameExists)
        {
            return ServiceResult.Failure("Nama kategori sudah digunakan.");
        }

        category.Name = name;

        await dbContext.SaveChangesAsync();

        return ServiceResult.Success("Kategori berhasil diperbarui.");
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        await using AppDbContext dbContext =
            await contextFactory.CreateDbContextAsync();

        ContactCategory? category =
            await dbContext.ContactCategories.FindAsync(id);

        if (category is null)
        {
            return ServiceResult.Failure("Kategori tidak ditemukan.");
        }

        bool categoryIsUsed =
            await dbContext.Contacts.AnyAsync(
                contact =>
                    contact.ContactCategoryId == id);

        if (categoryIsUsed)
        {
            return ServiceResult.Failure("Kategori tidak dapat dihapus karena masih digunakan oleh contact.");
        }

        dbContext.ContactCategories.Remove(category);
        await dbContext.SaveChangesAsync();

        return ServiceResult.Success("Kategori berhasil dihapus.");
    }
}