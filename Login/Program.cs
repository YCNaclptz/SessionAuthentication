using BLL;
using DAL;
using Login.Authentication;
using Login.Session;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddBllServices(builder.Configuration);
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IMySession, MySession>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddAuthentication(config =>
{
    config.AddScheme<CookieAuthentication>("Session", "Session");
    config.DefaultAuthenticateScheme = "Session";
    config.DefaultForbidScheme = "Session";
    config.DefaultChallengeScheme = "Session";
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();  // 這會在 /openapi/v1.json 建立端點
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "My API V1");
        options.RoutePrefix = "swagger";  // 改為 swagger 路徑
    });
}

app.UseHttpsRedirection();
app.UseAuthentication();  // 加入驗證中介軟體
app.UseAuthorization();   // 加入授權中介軟體
app.MapControllers();     // 加入控制器路由

app.Run();


