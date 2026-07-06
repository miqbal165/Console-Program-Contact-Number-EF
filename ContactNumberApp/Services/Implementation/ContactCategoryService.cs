using ContactNumberApp.Common;
using ContactNumberApp.Dtos;
using ContactNumberApp.Models;
using ContactNumberApp.Services.Interfaces;

namespace ContactNumberApp.Services.Implementation;

public class ContactCategoryService : IContactCategoryService
{
    public Task<IReadOnlyList<ContactCategory>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<ContactCategory?> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<ServiceResult> CreateAsync(CreateCategoryRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<ServiceResult> UpdateAsync(int id, UpdateCategoryRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<ServiceResult> DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }
}