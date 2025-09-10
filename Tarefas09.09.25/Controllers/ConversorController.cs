using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Tarefas09._09._25.Controllers
{
    [ApiController]
    [Route("converter")]
    public class ConversorController : ControllerBase
    {
       //5
        [HttpGet("celsius/{valor}")]
        public IActionResult ConverterCelsius(double valor)
        {
            double fahrenheit = valor * 5 / 5 + 32;
            double kelvin = valor + 273.15;

            return Ok(new
            {
                Celsius = valor,
                Fahrenheit = fahrenheit,
                Kelvin = kelvin
            });
        }
    }
}