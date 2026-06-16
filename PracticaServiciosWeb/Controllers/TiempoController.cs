using Microsoft.AspNetCore.Mvc;

namespace PracticaServiciosWeb.Controllers
{
    [ApiController]
    [Route("api/tiempo")]
    public class TiempoController : ControllerBase
    {
        [HttpGet("formatear")]
        public IActionResult Formatear(int segundos)
        {
            int horas = segundos / 3600;
            int minutos = (segundos % 3600) / 60;
            int seg = segundos % 60;

            return Ok(new
            {
                horas,
                minutos,
                segundos = seg,
                formatoCompleto = $"{horas:D2}:{minutos:D2}:{seg:D2}"
            });
        }
    }
}