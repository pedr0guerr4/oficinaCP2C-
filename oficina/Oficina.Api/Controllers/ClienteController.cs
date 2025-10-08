using Microsoft.AspNetCore.Mvc;
using Oficina.Api.Data;
using Oficina.Core;

namespace Oficina.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClienteController : BaseCrudController<Cliente>
{
    public ClienteController(OficinaContext db) : base(db) { }
}
