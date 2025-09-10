using Microsoft.AspNetCore.Mvc;

namespace Tarefas09._09._25.Controllers
{
    [ApiController]
    [Route("calc")]
    public class CalculadoraController : ControllerBase
    {
        //6
        [HttpGet] 
        public IActionResult Calcular([FromQuery] double a, [FromQuery] double b)
        {
            return Ok(new
            {
                Soma = a + b,
                Subtracao = a - b,
                Multiplicacao = a * b,
                Divisao = a / b
            });
        }
    }
}

