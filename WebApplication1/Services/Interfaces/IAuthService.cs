namespace WebApplication1.Services.Interfaces;

public interface IAuthService
{
    bool Login(string username, string password);
}