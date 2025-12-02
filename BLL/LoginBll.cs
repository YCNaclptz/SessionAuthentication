using DAL;
using Models;

namespace BLL;

public class LoginBll
{
    private readonly LoginDbContext dbContext;
    public LoginBll(LoginDbContext dbContext)
    {
        this.dbContext = dbContext;
    }
    public User? CheckLogin(string userId, string password)
    {
        var user = dbContext.Users
            .FirstOrDefault(u => u.UserId == userId && u.Password == password);
        return user;
    }
    public List<Authorization> GetUserAuthorizations(string userId)
    {
        var user = dbContext.Users
            .Where(u => u.UserId == userId)
            .SelectMany(u => u.Authentications)
            .ToList();
        return user;
    }
}
