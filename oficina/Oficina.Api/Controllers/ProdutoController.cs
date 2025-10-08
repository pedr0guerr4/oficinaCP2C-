using Microsoft.AspNetCore.Mvc;
using Oficina.Api.Data;
using Oficina.Core;

namespace Oficina.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutoController : BaseCrudController<Produto>
{
    public ProdutoController(OficinaContext db) : base(db) { }
}
