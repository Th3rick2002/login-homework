using WebApplication1.Models;
using WebApplication1.Repository.Interface;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    
    public AuthService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public User? Login(string username, string password)
    {
        var user = _userRepository.GetByUsername(username);
        if (user == null) return null;

        return user;
    }
}