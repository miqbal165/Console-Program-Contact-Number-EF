using ContactNumberApp.Common;
using ContactNumberApp.Dtos;
using ContactNumberApp.Models;

namespace ContactNumberApp.Services.Interfaces;

public interface IContactCategoryService
{
    Task<IReadOnlyList<ContactCategory>> GetAllAsync();
    Task<ContactCategory?> GetByIdAsync(int id);
    Task<ServiceResult> CreateAsync(CreateCategoryRequest request);
    Task<ServiceResult> UpdateAsync(int id, UpdateCategoryRequest request);
    Task<ServiceResult> DeleteAsync(int id);
}