using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Oficina.Core;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

[Authorize]
public class ProdutoController(IHttpClientFactory f) : Controller
{
    public async Task<IActionResult> Index()
    {
        var c = f.CreateClient("api");
        var list = await c.GetFromJsonAsync<List<Produto>>("/api/produto");
        return View(list);
    }

    public IActionResult Create() => View(new Produto());

    [HttpPost]
    public async Task<IActionResult> Create(Produto m)
    {
        var c = f.CreateClient("api");
        await c.PostAsync("/api/produto",
            new StringContent(JsonSerializer.Serialize(m), Encoding.UTF8, "application/json"));
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Edit(int id)
    {
        var c = f.CreateClient("api");
        var model = await c.GetFromJsonAsync<Produto>($"/api/produto/{id}");
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, Produto m)
    {
        var c = f.CreateClient("api");
        await c.PutAsync($"/api/produto/{id}",
            new StringContent(JsonSerializer.Serialize(m), Encoding.UTF8, "application/json"));
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var c = f.CreateClient("api");
        await c.DeleteAsync($"/api/produto/{id}");
        return RedirectToAction("Index");
    }
}
