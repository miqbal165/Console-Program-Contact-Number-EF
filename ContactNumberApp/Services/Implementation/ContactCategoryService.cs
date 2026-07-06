using ContactNumberApp.Common;
using ContactNumberApp.Data;
using ContactNumberApp.Dtos;
using ContactNumberApp.Models;
using ContactNumberApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ContactNumberApp.Services.Implementation;

public class ContactCategoryService : IContactCategoryService
{
    private readonly AppDbContext _db;

    public ContactCategoryService(AppDbContext db)
    {
        _db = db;
    }
    public async Task<IReadOnlyList<ContactCategory>> GetAllAsync()
    {
        return await _db.ContactCategories
            .AsNoTracking()
            .Include(category => category.Contacts)
            .OrderBy(category => category.Name)
            .ToListAsync();
    }

    public async Task<ContactCategory?> GetByIdAsync(int id)
    {
        return await _db.ContactCategories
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

        bool categoryExists =
            await _db.ContactCategories.AnyAsync(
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

        _db.ContactCategories.Add(category);
        await _db.SaveChangesAsync();

        return ServiceResult.Success("Kategori berhasil ditambahkan.");
    }

    public async Task<ServiceResult> UpdateAsync(int id, UpdateCategoryRequest request)
    {
        string name = request.Name.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            return ServiceResult.Failure("Nama kategori tidak boleh kosong.");
        }
        
        ContactCategory? category = await _db.ContactCategories.FindAsync(id);

        if (category is null)
        {
            return ServiceResult.Failure("Kategori tidak ditemukan.");
        }

        bool categoryNameExists =
            await _db.ContactCategories.AnyAsync(
                otherCategory =>
                    otherCategory.Name.ToLower() == name.ToLower() &&
                    otherCategory.Id != id);

        if (categoryNameExists)
        {
            return ServiceResult.Failure("Nama kategori sudah digunakan.");
        }

        category.Name = name;

        await _db.SaveChangesAsync();

        return ServiceResult.Success("Kategori berhasil diperbarui.");
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        ContactCategory? category =
            await _db.ContactCategories.FindAsync(id);

        if (category is null)
        {
            return ServiceResult.Failure("Kategori tidak ditemukan.");
        }

        bool categoryIsUsed =
            await _db.Contacts.AnyAsync(
                contact =>
                    contact.ContactCategoryId == id);

        if (categoryIsUsed)
        {
            return ServiceResult.Failure("Kategori tidak dapat dihapus karena masih digunakan oleh contact.");
        }

        _db.ContactCategories.Remove(category);
        await _db.SaveChangesAsync();

        return ServiceResult.Success("Kategori berhasil dihapus.");
    }
}