using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using BLL;
using Login.Session;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Login.Controllers;
[ApiController]
[Route("[controller]")]
public class LoginController(LoginBll loginBll, IMySession mySession) : ControllerBase
{

    [HttpPost("login")]
    public IActionResult Login(string name, string password)
    {
        var user = loginBll.CheckLogin(name, password);
        if (user == null)
        {
            return Ok("Invalid username or password");
        }
        var authorizations = loginBll.GetUserAuthorizations(user.UserId);
        mySession.SetString("Authorizations", JsonSerializer.Serialize(authorizations));

        return Ok("Login successful");
    }
}