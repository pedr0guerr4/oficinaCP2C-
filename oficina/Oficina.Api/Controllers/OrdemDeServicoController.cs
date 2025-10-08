using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Oficina.Api.Data;
using Oficina.Core;
using System.Threading.Tasks;

namespace Oficina.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdemDeServicoController : BaseCrudController<OrdemDeServico>
{
    public OrdemDeServicoController(OficinaContext db) : base(db) { }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, OrdemDeServico dto)
    {
        var os = await _db.Ordens.FirstOrDefaultAsync(x => x.Id == id);
        if (os == null) return NotFound();
        if (os.Status == StatusOs.Concluida) return BadRequest("OS concluída não pode ser editada.");

        os.ClienteId = dto.ClienteId;
        os.Descricao = dto.Descricao;
        os.Valor = dto.Valor;
        os.Status = dto.Status;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
