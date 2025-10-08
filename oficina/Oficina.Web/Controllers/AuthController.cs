using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

public class AuthController(IHttpClientFactory f) : Controller
{
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(string username, string password)
    {
        var c = f.CreateClient("api");
        var resp = await c.PostAsync("/api/auth/login",
            new StringContent(JsonSerializer.Serialize(new { username, password }), Encoding.UTF8, "application/json"));

        if (!resp.IsSuccessStatusCode) { ViewBag.Erro = "Credenciais inválidas"; return View(); }

        var id = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, username) }, "cookie");
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(id));
        return RedirectToAction("Index", "Cliente");
    }

    public async Task<IActionResult> Logout()
    { await HttpContext.SignOutAsync(); return RedirectToAction("Login"); }
}
