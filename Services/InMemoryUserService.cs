using System.Collections.Concurrent;
using UserManagementApi.Models;

namespace UserManagementApi.Services;

// Thread-safe in-memory implementation of the user store.
// Registered as a singleton so data persists for the lifetime of the app.
public class InMemoryUserService : IUserService
{
    private readonly ConcurrentDictionary<int, User> _users = new();
    private int _nextId = 0;

    public InMemoryUserService()
    {
        // Seed a couple of users so the API has data on first run.
        Create(new CreateUserRequest { Name = "Ada Lovelace", Email = "ada@example.com", Age = 36 });
        Create(new CreateUserRequest { Name = "Alan Turing", Email = "alan@example.com", Age = 41 });
    }

    public IEnumerable<User> GetAll() => _users.Values.OrderBy(u => u.Id);

    public User? GetById(int id) => _users.TryGetValue(id, out var user) ? user : null;

    public User Create(CreateUserRequest request)
    {
        var id = Interlocked.Increment(ref _nextId);
        var user = new User
        {
            Id = id,
            Name = request.Name,
            Email = request.Email,
            Age = request.Age
        };
        _users[id] = user;
        return user;
    }

    public User? Update(int id, UpdateUserRequest request)
    {
        if (!_users.TryGetValue(id, out var user))
            return null;

        user.Name = request.Name;
        user.Email = request.Email;
        user.Age = request.Age;
        return user;
    }

    public bool Delete(int id) => _users.TryRemove(id, out _);

    public bool EmailExists(string email, int? excludeId = null) =>
        _users.Values.Any(u =>
            u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
            (excludeId == null || u.Id != excludeId));
}
