using Microsoft.AspNetCore.Mvc;

namespace Tarefas09._09._25.Controllers
{
    [ApiController]
    [Route("login")]
    public class LoginController : ControllerBase
    {
        [HttpGet]
        public IActionResult Login(string usuario, string senha)
        {
            if (usuario == "Ange" && senha == "123")
                return Ok(new { token = "abc123" });

            return Unauthorized(new { erro = "Usuário ou senha inválidos" });
        }
    }
}
