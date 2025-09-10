using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Tarefas09._09._25.Models;

namespace Tarefas09._09._25.Controllers
{
    [ApiController]
    [Route("tarefas")]
    public class TarefaController : ControllerBase
    {
        private static List<Tarefa> tarefas = new List<Tarefa>();
        private static int proximoId = 1;
        //7
        [HttpPost] 
        public IActionResult Criar([FromBody] Tarefa tarefa)
        {
            tarefa.Id = proximoId++;
            tarefas.Add(tarefa);
            return CreatedAtAction(nameof(GetPorId), new { id = tarefa.Id }, tarefa);
        }

        [HttpGet] 
        public IActionResult GetTodas()
        {
            return Ok(tarefas);
        }

        [HttpGet("{id}")] 
        public IActionResult GetPorId(int id)
        {
            var tarefa = tarefas.FirstOrDefault(t => t.Id == id);
            if (tarefa is null) return NotFound(new { erro = "Tarefa não encontrada" });
            return Ok(tarefa);
        }

        [HttpPut("{id}")] 
        public IActionResult Atualizar(int id, [FromBody] Tarefa tarefaAtualizada)
        {
            var tarefa = tarefas.FirstOrDefault(t => t.Id == id);
            if (tarefa is null) return NotFound(new { erro = "Tarefa não encontrada" });

            tarefa.Titulo = tarefaAtualizada.Titulo;
            tarefa.Concluida = tarefaAtualizada.Concluida;

            return Ok(tarefa);
        }

        [HttpDelete("{id}")] 
        public IActionResult Deletar(int id)
        {
            var tarefa = tarefas.FirstOrDefault(t => t.Id == id);
            if (tarefa is null) return NotFound(new { erro = "Tarefa não encontrada" });

            tarefas.Remove(tarefa);
            return Ok(new { mensagem = $"Tarefa '{tarefa.Titulo}' removida com sucesso!" });
        }
    }
}
