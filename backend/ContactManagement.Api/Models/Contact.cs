namespace ContactManagement.Api.Models;

public class Contact
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    // Adresa
    public string? Street { get; set; } = string.Empty;
    public string? City { get; set; } = string.Empty;
    public string? PostalCode { get; set; } = string.Empty;
    public string? Country { get; set; } = string.Empty;

    public string? Description { get; set; } = string.Empty;

    // Navigation properties
    public ICollection<PhoneNumber> PhoneNumbers { get; set; } = new List<PhoneNumber>();
    public ICollection<Email> Emails { get; set; } = new List<Email>();
    public ICollection<ContactTag> ContactTags { get; set; } = new List<ContactTag>();
}