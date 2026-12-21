namespace User.Services;
using User.Models;

public class UserService : IUserService
{
    public List<Models.User> GetAllUsers()
    { 
        var users = new List<User>();
        users.Add(new User { Id = 1, Username = "user1", Password = "password1" });
        users.Add(new User { Id = 2, Username = "user2", Password = "password2" });
        users.Add(new User { Id = 3, Username = "user3", Password = "password3" });
        return users;
    }
}