using Microsoft.AspNetCore.Mvc;

namespace PracticaServiciosWeb.Controllers
{
    [ApiController]
    [Route("api/hola")]
    public class HolaController : ControllerBase
    {
        [HttpGet("saludo")]
        public IActionResult Saludo(string nombre)
        {
            return Ok(new
            {
                mensaje = $"Hola {nombre}, bienvenido"
            });
        }
    }
}