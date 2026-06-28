using Microsoft.AspNetCore.Mvc;
using UserManagementApi.Models;
using UserManagementApi.Services;

namespace UserManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _service;

    public UsersController(IUserService service)
    {
        _service = service;
    }

    // GET /api/users
    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAll()
    {
        return Ok(_service.GetAll());
    }

    // GET /api/users/{id}
    [HttpGet("{id:int}")]
    public ActionResult<User> GetById(int id)
    {
        var user = _service.GetById(id);
        if (user is null)
            return NotFound(new { error = $"User with id {id} not found." });

        return Ok(user);
    }

    // POST /api/users
    [HttpPost]
    public ActionResult<User> Create([FromBody] CreateUserRequest request)
    {
        // [ApiController] auto-returns 400 on model validation failure,
        // so here we only need the business rule check.
        if (_service.EmailExists(request.Email))
            return Conflict(new { error = "A user with this email already exists." });

        var user = _service.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
    }

    // PUT /api/users/{id}
    [HttpPut("{id:int}")]
    public ActionResult<User> Update(int id, [FromBody] UpdateUserRequest request)
    {
        if (_service.GetById(id) is null)
            return NotFound(new { error = $"User with id {id} not found." });

        if (_service.EmailExists(request.Email, excludeId: id))
            return Conflict(new { error = "A user with this email already exists." });

        var updated = _service.Update(id, request);
        return Ok(updated);
    }

    // DELETE /api/users/{id}
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (!_service.Delete(id))
            return NotFound(new { error = $"User with id {id} not found." });

        return NoContent();
    }
}
