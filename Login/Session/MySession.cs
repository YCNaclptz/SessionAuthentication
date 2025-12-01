using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using Models;

namespace Login.Session;



public class MySession : IMySession
{
    private IMemoryCache _cache;
    private HttpContext _context;
    private string? _sessionId;

    public void InitializeSession(IMemoryCache cache, HttpContext httpContext)
    {
        _cache = cache;
        _context = httpContext;
        _sessionId = _context.Request.Cookies[".AspNetCore.Session"];
        if (string.IsNullOrEmpty(_sessionId))
        {
            _sessionId = Guid.NewGuid().ToString();
            _context.Response.Cookies.Append(".AspNetCore.Session", _sessionId);
        }
    }
    public string? GetString(string key)
    {
        if (_sessionId == null) return null;
        var hasValue = _cache.TryGetValue(_sessionId, out Dictionary<string, string> dict);
        if (hasValue)
        {
            if (dict.TryGetValue(key, out var value))
            {
                return value;
            }
        }
        return null;
    }
    public void SetString(string key, string value)
    {
        if (_sessionId == null) return;
        var hasValue = _cache.TryGetValue(_sessionId, out Dictionary<string, string> dict);
        if (hasValue)
        {
            dict[key] = value;
        }
    }
}