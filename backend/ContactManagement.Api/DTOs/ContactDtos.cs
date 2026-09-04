using System.ComponentModel.DataAnnotations;

namespace ContactManagement.Api.DTOs;

// Response DTO-ovi

public class ContactDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Street { get; set; }
    public string? City { get; set; }
    public string? PostalCode { get; set; }
    public string? Country { get; set; }
    public string? Description { get; set; }

    public List<PhoneNumberDto> PhoneNumbers { get; set; } = new();
    public List<EmailDto> Emails { get; set; } = new();
    public List<TagDto> Tags { get; set; } = new();
}

public class PhoneNumberDto
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}

public class EmailDto
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}

public class TagDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

// Request DTO-ovi 

public class CreateContactDto
{
    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Street { get; set; }

    [MaxLength(100)]
    public string? City { get; set; }

    [MaxLength(20)]
    public string? PostalCode { get; set; }

    [MaxLength(100)]
    public string? Country { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    public List<CreatePhoneNumberDto> PhoneNumbers { get; set; } = new();
    public List<CreateEmailDto> Emails { get; set; } = new();
    public List<string> Tags { get; set; } = new();
}

public class CreatePhoneNumberDto
{
    [Required, MaxLength(30)]
    public string Type { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string Value { get; set; } = string.Empty;
}

public class CreateEmailDto
{
    [Required, MaxLength(30)]
    public string Type { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Value { get; set; } = string.Empty;
}

public class UpdateContactDto : CreateContactDto
{
}