using System.Text.Json;
using Login.Session;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Login.Authorization;

public class AuthorizationFilterAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var session = context.HttpContext.Items["Session"] as IMySession;
        var route = context.HttpContext.Request.Path.Value;
        var sessionValue = session.GetString("Authorizations");
        IEnumerable<Models.Authorization> authorizations = Enumerable.Empty<Models.Authorization>();
        if (sessionValue != null)
        {
            authorizations = JsonSerializer.Deserialize<IEnumerable<Models.Authorization>>(sessionValue);
        }
        
        if (!authorizations.Any(a => a.Action == route))
        {
            context.Result = new ForbidResult();
        }
    }
}
