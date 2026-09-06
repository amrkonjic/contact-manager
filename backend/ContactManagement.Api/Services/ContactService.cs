using ContactManagement.Api.Data;
using ContactManagement.Api.DTOs;
using ContactManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ContactManagement.Api.Services;

public class ContactService : IContactService
{
    private readonly AppDbContext _context;

    public ContactService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<ContactDto>> GetAllAsync(ContactQueryParameters parameters)
    {
        var page = parameters.Page < 1 ? 1 : parameters.Page;
        var pageSize = Math.Clamp(parameters.PageSize, 1, 100);

        var query = _context.Contacts
            .Include(c => c.PhoneNumbers)
            .Include(c => c.Emails)
            .Include(c => c.ContactTags).ThenInclude(ct => ct.Tag)
            .AsQueryable();

        // Search po imenu, prezimenu, e-mailu, telefonu, tagu
        if (!string.IsNullOrWhiteSpace(parameters.Search))
        {
            var search = parameters.Search.ToLower();
            query = query.Where(c =>
                c.FirstName.ToLower().Contains(search) ||
                c.LastName.ToLower().Contains(search) ||
                c.Emails.Any(e => e.Value.ToLower().Contains(search)) ||
                c.PhoneNumbers.Any(p => p.Value.ToLower().Contains(search)) ||
                c.ContactTags.Any(ct => ct.Tag.Name.ToLower().Contains(search)));
        }

        // Filter po točnom nazivu taga
        if (!string.IsNullOrWhiteSpace(parameters.Tag))
        {
            var tagLower = parameters.Tag.ToLower();
            query = query.Where(c => c.ContactTags.Any(ct => ct.Tag.Name.ToLower() == tagLower));
        }

        var totalCount = await query.CountAsync();

        // Sortiranje
        query = (parameters.SortBy?.ToLower(), parameters.SortDescending) switch
        {
            ("firstname", false) => query.OrderBy(c => c.FirstName),
            ("firstname", true) => query.OrderByDescending(c => c.FirstName),
            ("lastname", false) => query.OrderBy(c => c.LastName),
            ("lastname", true) => query.OrderByDescending(c => c.LastName),
            ("city", false) => query.OrderBy(c => c.City),
            ("city", true) => query.OrderByDescending(c => c.City),
            _ => query.OrderBy(c => c.LastName) // default
        };

        var contacts = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<ContactDto>
        {
            Items = contacts.Select(MapToDto).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<ContactDto?> GetByIdAsync(int id)
    {
        var contact = await _context.Contacts
            .Include(c => c.PhoneNumbers)
            .Include(c => c.Emails)
            .Include(c => c.ContactTags).ThenInclude(ct => ct.Tag)
            .FirstOrDefaultAsync(c => c.Id == id);

        return contact is null ? null : MapToDto(contact);
    }

    public async Task<ContactDto> CreateAsync(CreateContactDto dto)
    {
        var contact = new Contact
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Street = dto.Street,
            City = dto.City,
            PostalCode = dto.PostalCode,
            Country = dto.Country,
            Description = dto.Description,
            PhoneNumbers = dto.PhoneNumbers
                .Select(p => new PhoneNumber { Type = p.Type, Value = p.Value })
                .ToList(),
            Emails = dto.Emails
                .Select(e => new Email { Type = e.Type, Value = e.Value })
                .ToList()
        };

        contact.ContactTags = await ResolveTagsAsync(dto.Tags);

        _context.Contacts.Add(contact);
        await _context.SaveChangesAsync();

        return MapToDto(contact);
    }

    public async Task<bool> UpdateAsync(int id, UpdateContactDto dto)
    {
        var contact = await _context.Contacts
            .Include(c => c.PhoneNumbers)
            .Include(c => c.Emails)
            .Include(c => c.ContactTags)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (contact is null)
        {
            return false;
        }

        contact.FirstName = dto.FirstName;
        contact.LastName = dto.LastName;
        contact.Street = dto.Street;
        contact.City = dto.City;
        contact.PostalCode = dto.PostalCode;
        contact.Country = dto.Country;
        contact.Description = dto.Description;

        // Zamijeni telefone i e-mailove u potpunosti (jednostavnije nego diff-anje)
        _context.PhoneNumbers.RemoveRange(contact.PhoneNumbers);
        contact.PhoneNumbers = dto.PhoneNumbers
            .Select(p => new PhoneNumber { Type = p.Type, Value = p.Value, ContactId = contact.Id })
            .ToList();

        _context.Emails.RemoveRange(contact.Emails);
        contact.Emails = dto.Emails
            .Select(e => new Email { Type = e.Type, Value = e.Value, ContactId = contact.Id })
            .ToList();

        _context.ContactTags.RemoveRange(contact.ContactTags);
        contact.ContactTags = await ResolveTagsAsync(dto.Tags);

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var contact = await _context.Contacts.FindAsync(id);
        if (contact is null)
        {
            return false;
        }

        _context.Contacts.Remove(contact);
        await _context.SaveChangesAsync();
        return true;
    }

    // pomoćne metode 

    private async Task<List<ContactTag>> ResolveTagsAsync(List<string> tagNames)
    {
        var result = new List<ContactTag>();

        foreach (var name in tagNames.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var tag = await _context.Tags
                .FirstOrDefaultAsync(t => t.Name.ToLower() == name.ToLower());

            tag ??= new Tag { Name = name };

            result.Add(new ContactTag { Tag = tag });
        }

        return result;
    }

    private static ContactDto MapToDto(Contact contact)
    {
        return new ContactDto
        {
            Id = contact.Id,
            FirstName = contact.FirstName,
            LastName = contact.LastName,
            Street = contact.Street,
            City = contact.City,
            PostalCode = contact.PostalCode,
            Country = contact.Country,
            Description = contact.Description,
            PhoneNumbers = contact.PhoneNumbers
                .Select(p => new PhoneNumberDto { Id = p.Id, Type = p.Type, Value = p.Value })
                .ToList(),
            Emails = contact.Emails
                .Select(e => new EmailDto { Id = e.Id, Type = e.Type, Value = e.Value })
                .ToList(),
            Tags = contact.ContactTags
                .Select(ct => new TagDto { Id = ct.Tag.Id, Name = ct.Tag.Name })
                .ToList()
        };
    }


    public async Task<bool> AddTagAsync(int contactId, string tagName)
    {
        var contact = await _context.Contacts
            .Include(c => c.ContactTags).ThenInclude(ct => ct.Tag)
            .FirstOrDefaultAsync(c => c.Id == contactId);

        if (contact is null)
        {
            return false;
        }

        tagName = tagName.Trim();

        var alreadyHasTag = contact.ContactTags
            .Any(ct => ct.Tag != null && ct.Tag.Name.ToLower() == tagName.ToLower());

        if (alreadyHasTag)
        {
            return true; // već ima taj tag, nema se što raditi
        }

        var tag = await _context.Tags
            .FirstOrDefaultAsync(t => t.Name.ToLower() == tagName.ToLower());

        tag ??= new Tag { Name = tagName };

        contact.ContactTags.Add(new ContactTag { Contact = contact, Tag = tag });

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveTagAsync(int contactId, string tagName)
    {
        var contact = await _context.Contacts
            .Include(c => c.ContactTags).ThenInclude(ct => ct.Tag)
            .FirstOrDefaultAsync(c => c.Id == contactId);

        if (contact is null)
        {
            return false;
        }

        tagName = tagName.Trim();

        var contactTag = contact.ContactTags
            .FirstOrDefault(ct => ct.Tag.Name.ToLower() == tagName.ToLower());

        if (contactTag is null)
        {
            return false; // kontakt nema taj tag
        }

        _context.ContactTags.Remove(contactTag);
        await _context.SaveChangesAsync();
        return true;
    }

}