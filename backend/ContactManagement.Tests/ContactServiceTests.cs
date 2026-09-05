using ContactManagement.Api.Data;
using ContactManagement.Api.DTOs;
using ContactManagement.Api.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ContactManagement.Tests;

public class ContactServiceTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task CreateAsync_AddsContactWithPhoneAndEmail()
    {
        using var context = CreateContext();
        var service = new ContactService(context);

        var dto = new CreateContactDto
        {
            FirstName = "Test",
            LastName = "Osoba",
            PhoneNumbers = new List<CreatePhoneNumberDto>
            {
                new() { Type = "Mobile", Value = "+385911111111" }
            },
            Emails = new List<CreateEmailDto>
            {
                new() { Type = "Personal", Value = "test@example.com" }
            },
            Tags = new List<string> { "Friend" }
        };

        var result = await service.CreateAsync(dto);

        Assert.NotEqual(0, result.Id);
        Assert.Single(result.PhoneNumbers);
        Assert.Single(result.Emails);
        Assert.Single(result.Tags);
        Assert.Equal("Friend", result.Tags[0].Name);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenContactDoesNotExist()
    {
        using var context = CreateContext();
        var service = new ContactService(context);

        var result = await service.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenContactDoesNotExist()
    {
        using var context = CreateContext();
        var service = new ContactService(context);

        var result = await service.DeleteAsync(999);

        Assert.False(result);
    }

    [Fact]
    public async Task AddTagAsync_DoesNotThrow_WhenTagAlreadyExistsOnContact()
    {
        using var context = CreateContext();
        var service = new ContactService(context);

        var created = await service.CreateAsync(new CreateContactDto
        {
            FirstName = "Test",
            LastName = "Osoba",
            Tags = new List<string> { "work" }
        });

        var result = await service.AddTagAsync(created.Id, "work");

        Assert.True(result);

        var contact = await service.GetByIdAsync(created.Id);
        Assert.Single(contact!.Tags);
    }

    [Fact]
    public async Task GetAllAsync_FiltersBySearchTerm()
    {
        using var context = CreateContext();
        var service = new ContactService(context);

        await service.CreateAsync(new CreateContactDto { FirstName = "Ana", LastName = "Anić" });
        await service.CreateAsync(new CreateContactDto { FirstName = "Marko", LastName = "Marić" });

        var result = await service.GetAllAsync(new ContactQueryParameters { Search = "ana" });

        Assert.Single(result.Items);
        Assert.Equal("Ana", result.Items[0].FirstName);
    }
}