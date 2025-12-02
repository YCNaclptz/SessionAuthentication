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
    private string? _sessionId;
    public MySession(IMemoryCache cache)
    {
        _cache = cache;
    }
    public void InitializeSession(string sessionId)
    {
        _sessionId = sessionId;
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
        var hasValue = _cache.TryGetValue(_sessionId, out Dictionary<string, string> dict);
        if (hasValue)
        {
            dict[key] = value;
        }
    }
}