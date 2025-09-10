using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiServico.Controllers
{
    [Route("/")]
    [ApiController]
    public class PrincipalController : ControllerBase
    {
        [HttpGet]
        public IActionResult Principal()
        {
            var resultado = new { situacao = "ok", mensagem = "Api Serviço" };
            return Ok("API de Serviço está funcionando");
        }

        [HttpGet("Autor")]
        public IActionResult Autor()
        {
            var resultado = new { nome = "Thiago", email = "Cartuchomais@", telefone = "(69) 9 8446 3232" };
            return Ok(resultado);
        }

    }



}       
        
    

