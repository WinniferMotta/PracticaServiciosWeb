using Microsoft.AspNetCore.Mvc;

namespace PracticaServiciosWeb.Controllers
{
    [ApiController]
    [Route("api/propina")]
    public class PropinaController : ControllerBase
    {
        [HttpGet("calcular")]
        public IActionResult Calcular(double monto, double porcentaje)
        {
            double propina = monto * porcentaje / 100;
            double total = monto + propina;

            return Ok(new
            {
                montoOriginal = monto,
                propina,
                totalPagar = total
            });
        }
    }
}