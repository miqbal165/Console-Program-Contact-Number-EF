using ContactNumberApp.Common;
using ContactNumberApp.Data;
using ContactNumberApp.Dtos;
using ContactNumberApp.Models;
using ContactNumberApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ContactNumberApp.Services.Implementation;

public class ContactService : IContactService
{
    private readonly AppDbContext _db;

    public ContactService(AppDbContext db)
    {
        _db = db;
    }
    
    public async Task<IReadOnlyList<Contact>> GetAllAsync()
    {
        return await _db.Contacts
            .AsNoTracking()
            .Include(contact => contact.ContactCategory)
            .OrderBy(contact => contact.Name)
            .ToListAsync();
    }

    public async Task<Contact?> GetByIdAsync(int id)
    {
        return await _db.Contacts
            .AsNoTracking()
            .Include(contact => contact.ContactCategory)
            .FirstOrDefaultAsync(contact => contact.Id == id);
    }

    public async Task<ServiceResult> CreateAsync(CreateContactRequest request)
    {
        string name = request.Name.Trim();
        string phoneNumber = request.PhoneNumber.Trim();
        string? email = request.Email?.Trim().ToLowerInvariant() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name))
        {
            return ServiceResult.Failure("Nama tidak boleh kosong");
        }

        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            return ServiceResult.Failure("Nomor telepon tidak boleh kosong");
        }
    
        bool categoryExists = await _db.ContactCategories.AnyAsync(
            category => category.Id == request.ContactCategoryId
        );

        if (!categoryExists)
        {
            return ServiceResult.Failure("Category tidak ada");
        }

        bool phoneNumberExists = await _db.Contacts.AnyAsync(
                category => category.PhoneNumber == request.PhoneNumber
            );

        if (phoneNumberExists)
        {
            return ServiceResult.Failure("Nomor telepon sudah ada");
        }

        Contact contact = new Contact
        {
            Name = name, 
            PhoneNumber = phoneNumber, 
            Email = email, 
            ContactCategoryId = request.ContactCategoryId
        };
        
        _db.Contacts.Add(contact);
        await _db.SaveChangesAsync();
        
        return ServiceResult.Success("Berhasil membuat contact");
    }

    public async Task<ServiceResult> UpdateAsync(int id, UpdateContactRequest request)
    {
        string name = request.Name.Trim();
        string phoneNumber = request.PhoneNumber.Trim();
        string? email = request.Email?.Trim().ToLowerInvariant() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name))
        {
            return ServiceResult.Failure("Name tidak boleh kosong");
        }

        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            return ServiceResult.Failure("Nomor telepon tidak boleh kosong");
        }
        
        Contact? contact = await _db.Contacts.FindAsync(id);

        if (contact is null)
        {
            return ServiceResult.Failure("Contact tidak ditemukan");
        }
        
        bool categoryExists = await _db.ContactCategories.AnyAsync(
            category => category.Id == request.ContactCategoryId
            );

        if (!categoryExists)
        {
            return ServiceResult.Failure("Category tidak ada");
        }
        
        bool phoneNumberExists = await _db.Contacts.AnyAsync(
            otherContact => otherContact.PhoneNumber == phoneNumber 
                            && otherContact.Id != id);

        if (phoneNumberExists)
        {
            return ServiceResult.Failure("Nomor telepon sudah ada");
        }
        
        contact.Name = name;
        contact.PhoneNumber = phoneNumber;
        contact.Email = email;
        contact.ContactCategoryId = request.ContactCategoryId;
        
        await _db.SaveChangesAsync();

        return ServiceResult.Success("Berhasil mengubah contact");
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {

        Contact? contact = await _db.Contacts.FindAsync(id);

        if (contact is null)
        {
            return ServiceResult.Failure("Contact tidak ditemukan");
        }

        _db.Contacts.Remove(contact);
        await _db.SaveChangesAsync();

        return ServiceResult.Success("Berhasil menghapus contact");
    }
}