var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient("api", c =>
    c.BaseAddress = new Uri("http://localhost:5144")); // porta da API
builder.Services.AddAuthentication("cookie").AddCookie("cookie", o => o.LoginPath = "/Auth/Login");
builder.Services.AddAuthorization();

var app = builder.Build();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication(); app.UseAuthorization();
app.MapDefaultControllerRoute();
app.Run();
