
using Login.Authorization;
using Login.Session;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Login.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
[AuthorizationFilter]
public class BaseController: ControllerBase
{
    public MySession? MySession => HttpContext.Items["Session"] as MySession;
}