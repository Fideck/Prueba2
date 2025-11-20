using Microsoft.AspNetCore.Mvc;
using SistemaReservas.Models;
using SistemaReservas.Services;
using System;
using System.Collections.Generic;

namespace SistemaReservas.Controllers
{
    [ApiController]
[Route("api/[controller]")]
public class ReservaController : ControllerBase
{
    private readonly ReservaService _service;

    public ReservaController(ReservaService service)
    {
        _service = service;
    }

    [HttpPost("CrearReserva")]
    public IActionResult CrearReserva([FromBody] Reserva reserva)
    {
        if (reserva == null)
            return BadRequest("Reserva inválida.");

        var resultado = _service.CrearReserva(reserva.IdMesa, reserva.Cliente, reserva.Fecha, reserva.Hora);

        if (!resultado)
            return BadRequest("Mesa no disponible o no existe.");

        return Ok("Reserva creada correctamente.");
    }

    [HttpGet("ListarReservas")]
    public ActionResult<List<Reserva>> ListarReservas() => _service.ListarReservas();

[HttpGet("MesaDisponible/{idMesa}")]
public ActionResult<bool> MesaDisponible(int idMesa, [FromQuery] DateTime fecha, [FromQuery] TimeSpan hora)
{
    return _service.MesaDisponible(idMesa, fecha, hora);
}

}

}
