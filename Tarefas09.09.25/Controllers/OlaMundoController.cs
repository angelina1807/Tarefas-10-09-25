using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Tarefas09._09._25.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OlaMundoController : ControllerBase
    {
        //1
        [HttpGet("Hello")]
        public IActionResult Get()
        {
            string mensagem = "Olá, Mundo!";
            return Ok(new { mensagem });
        }
        //2
        [HttpGet("DataHora")]
        public IActionResult DataHora()
        {
            string data = DateTime.Now.ToLongDateString();
            string hora = DateTime.Now.ToShortTimeString();
            return Ok(new
            {
                data,
                hora
            });
        }
        //3
        [HttpGet("tabuada/{numero}")]
        public IActionResult Tabuada(int numero)
        {
            var resultado = new List<string>();
            for (int i = 1; i <= 10; i++)
            {
                resultado.Add($"{numero} x {i} = {numero * i}");
            }
            return Ok(resultado);
        }
    }
}