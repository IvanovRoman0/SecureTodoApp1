using SecureTodoApp.Core.Models;

namespace SecureTodoApp.Services.Interfaces
{
    public interface IAuthService
    {
        (bool success, string message) Register(string username, string password);
        (bool success, User? user, string message) Login(string username, string password);
    }
}