using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Repository.Interface;

namespace WebApplication1.Repository;

public class UserRepository : IUserRepository
{
    private readonly AppDBContext _context;
    
    public UserRepository(AppDBContext context)
    {
        _context = context;
    }

    public User? GetByUsername(string username)
    {
        return _context.Users.FirstOrDefault(u => u.Username == username);
    }
}