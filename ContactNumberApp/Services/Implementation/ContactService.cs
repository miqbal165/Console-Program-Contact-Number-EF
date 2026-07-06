using ContactNumberApp.Common;
using ContactNumberApp.Data;
using ContactNumberApp.Dtos;
using ContactNumberApp.Models;
using ContactNumberApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ContactNumberApp.Services.Implementation;

public class ContactService(IDbContextFactory<AppDbContext> contextFactory) : IContactService
{
    public async Task<IReadOnlyList<Contact>> GetAllAsync()
    {
        await using AppDbContext dbContext = await contextFactory.CreateDbContextAsync();

        return await dbContext.Contacts
            .AsNoTracking()
            .Include(contact => contact.ContactCategory)
            .OrderBy(contact => contact.Name)
            .ToListAsync();
    }

    public async Task<Contact?> GetByIdAsync(int id)
    {
        await using AppDbContext dbContext = await contextFactory.CreateDbContextAsync();

        return await dbContext.Contacts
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
            return ServiceResult.Failure("Name is not empty");
        }

        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            return ServiceResult.Failure("Phone number is not empty");
        }
        
        await using AppDbContext dbContext = await contextFactory.CreateDbContextAsync();

        bool categoryExists = await dbContext.ContactCategories.AnyAsync(
            category => category.Id == request.ContactCategoryId
        );

        if (!categoryExists)
        {
            return ServiceResult.Failure("Category does not exist");
        }

        bool phoneNumberExists = await dbContext.Contacts.AnyAsync(
                category => category.PhoneNumber == request.PhoneNumber
            );

        if (phoneNumberExists)
        {
            return ServiceResult.Failure("Phone number already exists");
        }

        Contact contact = new Contact
        {
            Name = name, 
            PhoneNumber = phoneNumber, 
            Email = email, 
            ContactCategoryId = request.ContactCategoryId
        };
        
        dbContext.Contacts.Add(contact);
        await dbContext.SaveChangesAsync();
        
        return ServiceResult.Success("Successfully created a new contact");
    }

    public async Task<ServiceResult> UpdateAsync(int id, CreateContactRequest request)
    {
        string name = request.Name.Trim();
        string phoneNumber = request.PhoneNumber.Trim();
        string? email = request.Email?.Trim().ToLowerInvariant() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name))
        {
            return ServiceResult.Failure("Name is not empty");
        }

        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            return ServiceResult.Failure("Phone number is not empty");
        }

        await using AppDbContext dbContext = await contextFactory.CreateDbContextAsync();

        Contact? contact = await dbContext.Contacts.FindAsync(id);

        if (contact is null)
        {
            return ServiceResult.Failure("Contact does not exist");
        }
        
        bool categoryExists = await dbContext.ContactCategories.AnyAsync(
            category => category.Id == request.ContactCategoryId
            );

        if (!categoryExists)
        {
            return ServiceResult.Failure("Category does not exist");
        }
        
        bool phoneNumberExists = await dbContext.Contacts.AnyAsync(
            otherContact => otherContact.PhoneNumber == phoneNumber 
                            && otherContact.Id != id);

        if (phoneNumberExists)
        {
            return ServiceResult.Failure("Phone number already exists");
        }
        
        contact.Name = name;
        contact.PhoneNumber = phoneNumber;
        contact.Email = email;
        contact.ContactCategoryId = request.ContactCategoryId;
        
        await dbContext.SaveChangesAsync();

        return ServiceResult.Success("Successfully updated a contact");
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        await using AppDbContext dbContext = await contextFactory.CreateDbContextAsync();

        Contact? contact = await dbContext.Contacts.FindAsync(id);

        if (contact is null)
        {
            return ServiceResult.Failure("Contact does not exist");
        }

        dbContext.Contacts.Remove(contact);
        await dbContext.SaveChangesAsync();

        return ServiceResult.Success("Successfully deleted a contact");
    }
}