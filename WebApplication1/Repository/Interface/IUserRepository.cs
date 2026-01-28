using WebApplication1.Models;

namespace WebApplication1.Repository.Interface;

public interface IUserRepository
{
    User? GetByUsername(string username);
}