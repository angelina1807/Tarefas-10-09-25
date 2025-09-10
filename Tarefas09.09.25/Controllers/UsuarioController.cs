using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Tarefas09._09._25.Models;

namespace Tarefas09._09._25.Controllers
{
    [ApiController]
    [Route("usuarios")]
    public class UsuarioController : ControllerBase
    {
        private static List<Usuario> usuarios = new List<Usuario>();
        private static int proximoId = 1;
        //4
        [HttpGet]
        public IActionResult GetTodos()
        {
            return Ok(usuarios);
        }

        // GET 
        [HttpGet("{id}")]
        public IActionResult GetPorId(int id)
        {
            var usuario = usuarios.FirstOrDefault(u => u.Id == id);
            if (usuario is null)
                return NotFound(new { erro = "Usuário não encontrado" });

            return Ok(usuario);
        }

        // POST 
        [HttpPost]
        public IActionResult Cadastrar([FromBody] Usuario usuario)
        {
            usuario.Id = proximoId++;
            usuarios.Add(usuario);
            return CreatedAtAction(nameof(GetPorId), new { id = usuario.Id }, usuario);
        }

        // DELETE 
        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            var usuario = usuarios.FirstOrDefault(u => u.Id == id);
            if (usuario is null)
                return NotFound(new { erro = "Usuário não encontrado" });

            usuarios.Remove(usuario);
            return Ok(new { mensagem = $"Usuário {usuario.Nome} removido com sucesso!" });
        }
    }
}
