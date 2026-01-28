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

    public bool Login(string username, string password)
    {
        var user = _userRepository.GetByUsername(username);
        if (user == null) return false;
        
        return user.Password == password;
    }
}