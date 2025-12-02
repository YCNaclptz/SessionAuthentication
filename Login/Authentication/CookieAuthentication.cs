using System.Security.Claims;
using Login.Session;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Caching.Memory;

namespace Login.Authentication;

public class CookieAuthentication : IAuthenticationHandler
{
    private readonly IMemoryCache _cache;
    private readonly IMySession _mySession;
    private string _sessionId;
    private AuthenticationScheme _scheme;
    private HttpContext _context;
    public CookieAuthentication(IMemoryCache cache, IMySession mySession)
    {
        this._cache = cache;
        this._mySession = mySession;
    }
    public Task<AuthenticateResult> AuthenticateAsync()
    {
        if (_cache.TryGetValue(_sessionId, out Dictionary<string, string> value))
        {
            _cache.Set(_sessionId, value, TimeSpan.FromMinutes(20));
            _mySession.InitializeSession( _sessionId);
            _context.Items["Session"] = _mySession;

            ClaimsIdentity identity = new ClaimsIdentity("Id");
            identity.AddClaims(new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, _sessionId)
            });
            return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), "Session")));
        }
        return Task.FromResult(AuthenticateResult.Fail("Session not found"));
    }

    public Task ChallengeAsync(AuthenticationProperties? properties)
    {
        _context.Response.StatusCode = 401;
        return Task.CompletedTask;
    }

    public Task ForbidAsync(AuthenticationProperties? properties)
    {
        _context.Response.StatusCode = 403;
        return Task.CompletedTask;
    }

    public Task InitializeAsync(AuthenticationScheme scheme, HttpContext context)
    {
        this._scheme = scheme;
        this._context = context;

        if (!TryGetSessionCookie(out string id) || !_cache.TryGetValue(id, out var dict))
        {
            var sessionId = Guid.NewGuid().ToString();
            _sessionId = sessionId;
            context.Response.Cookies.Append(".AspNetCore.Session", sessionId);
            _cache.Set(sessionId, new Dictionary<string, string>());
        }
        return Task.CompletedTask;
    }

    private bool TryGetSessionCookie(out string id)
    {
        var hasCookie = _context.Request.Cookies.TryGetValue(".AspNetCore.Session", out id);
        _sessionId = id;
        return hasCookie;
    }
}