namespace Models;

public class Authentication: BaseModel
{
    public string AuthenticationId { get; set; }
    public string Action { get; set; }
    public IList<User> Users { get; set; }
}
