using ContactManagement.Api.DTOs;

namespace ContactManagement.Api.Services;

public interface IContactService
{
    Task<PagedResult<ContactDto>> GetAllAsync(ContactQueryParameters parameters);
    Task<ContactDto?> GetByIdAsync(int id);
    Task<ContactDto> CreateAsync(CreateContactDto dto);
    Task<bool> UpdateAsync(int id, UpdateContactDto dto);
    Task<bool> DeleteAsync(int id);
}