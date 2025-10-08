using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Oficina.Core;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

[Authorize]
public class ClienteController(IHttpClientFactory f) : Controller
{
    public async Task<IActionResult> Index()
    {
        var c = f.CreateClient("api");
        var list = await c.GetFromJsonAsync<List<Cliente>>("/api/cliente");
        return View(list);
    }

    public IActionResult Create() => View(new Cliente());

    [HttpPost]
    public async Task<IActionResult> Create(Cliente m)
    {
        var c = f.CreateClient("api");
        await c.PostAsync("/api/cliente",
            new StringContent(JsonSerializer.Serialize(m), Encoding.UTF8, "application/json"));
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Edit(int id)
    {
        var c = f.CreateClient("api");
        var model = await c.GetFromJsonAsync<Cliente>($"/api/cliente/{id}");
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, Cliente m)
    {
        var c = f.CreateClient("api");
        await c.PutAsync($"/api/cliente/{id}",
            new StringContent(JsonSerializer.Serialize(m), Encoding.UTF8, "application/json"));
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var c = f.CreateClient("api");
        await c.DeleteAsync($"/api/cliente/{id}");
        return RedirectToAction("Index");
    }
}
