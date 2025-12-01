namespace Models;

public class User: BaseModel
{
    public string UserId { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }
    public IList<Authentication> Authentications { get; set; }
}
