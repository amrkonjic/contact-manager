using ContactManagement.Api.DTOs;
using ContactManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ContactManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactsController : ControllerBase
{
    private readonly IContactService _contactService;

    public ContactsController(IContactService contactService)
    {
        _contactService = contactService;
    }

    // GET: api/contacts
    [HttpGet]
    public async Task<ActionResult<PagedResult<ContactDto>>> GetAll([FromQuery] ContactQueryParameters parameters)
    {
        var result = await _contactService.GetAllAsync(parameters);
        return Ok(result);
    }

    // GET: api/contacts/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ContactDto>> GetById(int id)
    {
        var contact = await _contactService.GetByIdAsync(id);

        if (contact is null)
        {
            return NotFound(new { message = $"Contact with id {id} was not found." });
        }

        return Ok(contact);
    }

    // POST: api/contacts
    [HttpPost]
    public async Task<ActionResult<ContactDto>> Create(CreateContactDto dto)
    {
        var created = await _contactService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT: api/contacts/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateContactDto dto)
    {
        var updated = await _contactService.UpdateAsync(id, dto);

        if (!updated)
        {
            return NotFound(new { message = $"Contact with id {id} was not found." });
        }

        return NoContent();
    }

    // DELETE: api/contacts/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _contactService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound(new { message = $"Contact with id {id} was not found." });
        }

        return NoContent();
    }

    // POST: api/contacts/5/tags
    [HttpPost("{id:int}/tags")]
    public async Task<IActionResult> AddTag(int id, [FromBody] string tagName)
    {
        if (string.IsNullOrWhiteSpace(tagName))
        {
            return BadRequest(new { message = "Tag name cannot be empty." });
        }

        var success = await _contactService.AddTagAsync(id, tagName);

        if (!success)
        {
            return NotFound(new { message = $"Contact with id {id} was not found." });
        }

        return NoContent();
    }

    // DELETE: api/contacts/5/tags/Rad
    [HttpDelete("{id:int}/tags/{tagName}")]
    public async Task<IActionResult> RemoveTag(int id, string tagName)
    {
        var success = await _contactService.RemoveTagAsync(id, tagName);

        if (!success)
        {
            return NotFound(new { message = $"Tag '{tagName}' was not found on contact {id}." });
        }

        return NoContent();
    }

}