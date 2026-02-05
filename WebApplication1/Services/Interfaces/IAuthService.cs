using WebApplication1.Models;

namespace WebApplication1.Services.Interfaces;

public interface IAuthService
{
    User? Login(string username, string password);
}