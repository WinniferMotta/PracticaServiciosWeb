using Microsoft.AspNetCore.Mvc;
using PracticaServiciosWeb.Models;

namespace PracticaServiciosWeb.Controllers
{
    [ApiController]
    [Route("api/notas")]
    public class NotasController : ControllerBase
    {
        [HttpPost("estadisticas")]
        public IActionResult Estadisticas([FromBody] NotasRequest request)
        {
            double promedio = request.Notas.Average();
            int mayor = request.Notas.Max();
            int menor = request.Notas.Min();

            int aprobados = request.Notas.Count(n => n >= 70);
            int reprobados = request.Notas.Count(n => n < 70);

            return Ok(new
            {
                promedio,
                notaMayor = mayor,
                notaMenor = menor,
                cantidadAprobados = aprobados,
                cantidadReprobados = reprobados
            });
        }
    }
}