using Microsoft.AspNetCore.Mvc;

namespace PracticaServiciosWeb.Controllers
{
    [ApiController]
    [Route("api/texto")]
    public class TextoController : ControllerBase
    {
        [HttpGet("contar")]
        public IActionResult Contar(string texto)
        {
            int palabras = texto.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
            int caracteres = texto.Length;

            int vocales = 0;
            foreach (char c in texto.ToLower())
            {
                if ("aeiouáéíóú".Contains(c))
                {
                    vocales++;
                }
            }

            return Ok(new
            {
                palabras,
                caracteres,
                vocales
            });
        }

        [HttpGet("invertir")]
        public IActionResult Invertir(string texto)
        {
            char[] letras = texto.ToCharArray();
            Array.Reverse(letras);

            return Ok(new string(letras));
        }
    }
}