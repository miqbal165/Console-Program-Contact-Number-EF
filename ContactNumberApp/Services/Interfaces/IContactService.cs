using ContactNumberApp.Common;
using ContactNumberApp.Dtos;
using ContactNumberApp.Models;

namespace ContactNumberApp.Services.Interfaces;

public interface IContactService
{
    Task<IReadOnlyList<Contact>> GetAllAsync();
    Task<Contact?> GetByIdAsync(int id);
    Task<ServiceResult> CreateAsync(CreateContactRequest request);
    Task<ServiceResult> UpdateAsync(int id, UpdateContactRequest request);
    Task<ServiceResult> DeleteAsync(int id);
}