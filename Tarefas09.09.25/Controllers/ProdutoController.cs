using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Tarefas09._09._25.Models;

namespace Tarefas09._09._25.Controllers
{
    [ApiController]
    [Route("produtos")]
    public class ProdutoController : ControllerBase
    {
        private static List<Produto> produtos = new List<Produto>();
        private static int proximoId = 1;

        //8
        [HttpGet]
        public IActionResult GetTodos([FromQuery] decimal? minPreco, [FromQuery] decimal? maxPreco)
        {
            var lista = produtos.AsEnumerable();

            if (minPreco.HasValue)
                lista = lista.Where(p => p.Preco >= minPreco.Value);

            if (maxPreco.HasValue)
                lista = lista.Where(p => p.Preco <= maxPreco.Value);

            return Ok(lista);
        }

       
        [HttpPost]
        public IActionResult Adicionar([FromBody] Produto produto)
        {
            produto.Id = proximoId++;
            produtos.Add(produto);
            return Ok(produto);
        }
    }
}
