using Microsoft.AspNetCore.Mvc;

namespace PracticaServiciosWeb.Controllers
{
    [ApiController]
    [Route("api/edad")]
    public class EdadController : ControllerBase
    {
        [HttpGet("calcular")]
        public IActionResult Calcular(DateTime fechaNacimiento)
        {
            int edad = DateTime.Today.Year - fechaNacimiento.Year;

            if (fechaNacimiento > DateTime.Today.AddYears(-edad))
            {
                edad--;
            }

            string signo;

            int dia = fechaNacimiento.Day;
            int mes = fechaNacimiento.Month;

            if ((mes == 3 && dia >= 21) || (mes == 4 && dia <= 19))
                signo = "Aries";
            else if ((mes == 4 && dia >= 20) || (mes == 5 && dia <= 20))
                signo = "Tauro";
            else if ((mes == 5 && dia >= 21) || (mes == 6 && dia <= 20))
                signo = "Géminis";
            else if ((mes == 6 && dia >= 21) || (mes == 7 && dia <= 22))
                signo = "Cáncer";
            else
                signo = "Otro";

            return Ok(new
            {
                edad,
                signoZodiacal = signo
            });
        }
    }
}