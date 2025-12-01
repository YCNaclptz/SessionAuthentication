using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;

namespace Login.Session;
public interface IMySession
{
    string? GetString(string key);
    void InitializeSession(IMemoryCache cache, HttpContext httpContext);
    void SetString(string key, string value);
}