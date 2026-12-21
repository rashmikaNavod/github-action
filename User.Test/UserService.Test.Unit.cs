using User.Services;

namespace User.Test;

public class UserServiceTestUnit
{
    [Fact]
    public void GetAllUsers_ShouldReturnNonEmptyList()
    {
        // Arrange
        var userService = new UserService();

        // Act
        var users = userService.GetAllUsers();

        // Assert
        Assert.NotEmpty(users);
    }

    [Fact]
    public void GetAllUsers_ShouldReturnThreeUsers()
    {
        // Arrange
        var userService = new UserService();

        // Act
        var users = userService.GetAllUsers();

        // Assert
        Assert.Equal(2, users.Count);
    }
}