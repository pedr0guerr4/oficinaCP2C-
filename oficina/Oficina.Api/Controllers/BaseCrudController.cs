using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Oficina.Api.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Oficina.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BaseCrudController<T> : ControllerBase where T : class
{
    protected readonly OficinaContext _db;
    public BaseCrudController(OficinaContext db) { _db = db; }

    [HttpGet] public async Task<ActionResult<IEnumerable<T>>> Get() => await _db.Set<T>().ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<T>> GetOne(int id)
        => await _db.Set<T>().FindAsync(id) is { } e ? e : NotFound();

    [HttpPost]
    public async Task<ActionResult<T>> Post([FromBody] T e)
    {
        _db.Add(e); await _db.SaveChangesAsync();
        var id = (int)(e!.GetType().GetProperty("Id")!.GetValue(e)!);
        return CreatedAtAction(nameof(GetOne), new { id }, e);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] T e)
    {
        typeof(T).GetProperty("Id")?.SetValue(e, id);
        _db.Entry(e).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var set = _db.Set<T>();
        var entity = await set.FindAsync(id);
        if (entity == null) return NotFound();
        set.Remove(entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
