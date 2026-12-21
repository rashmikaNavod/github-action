namespace User.Services;
using User.Models;

public interface IUserService
{
    List<User> GetAllUsers();
}