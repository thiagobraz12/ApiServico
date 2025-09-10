using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ApiServico.Models.Dtos;


namespace ApiServico.Controllers
{
    [Route("/chamados")]
    [ApiController]
    public class ChamadoController : ControllerBase
    {
        private static List<Chamado> chamados = new List<Chamado>()
        {
            new Chamado { Id = 1, Titulo = "Erro do sistema", Descricao = "O sistema apresenta um erro ao tentar salvar os dados.", Status = "Aberto" },
            new Chamado { Id = 2, Titulo = "Solicitação de melhoria", Descricao = "Gostaria de sugerir uma melhoria na interface do usuário.", Status = "Em andamento" },
            new Chamado { Id = 3, Titulo = "Dúvida sobre funcionalidade", Descricao = "Preciso de mais informações sobre como utilizar a funcionalidade X.", Status = "Fechado" },
            new Chamado { Id = 4, Titulo = "Erro no sistema", Descricao = "O sistema esta fora.", Status = "Aberto" },
        };

        private static int proximoId = 5;

        [HttpGet]
        public IActionResult BuscarTodos()
        {
            return Ok(chamados);
        }
        
        [HttpGet("{id}")]
        public IActionResult BuscarPorId(int id)
        {
            var chamado = chamados.FirstOrDefault(c => c.Id == id);
            if (chamado == null)
            {
                return NotFound();
            }
            return Ok(chamado);
        }

        [HttpPost]
        public IActionResult CriarChamado([FromBody] ChamdadoDto novoChamado)
        {
            var chamado = new Chamado()
            {
                Id = proximoId++,
                Titulo = novoChamado.Titulo,
                Descricao = novoChamado.Descricao,
                Status = "Aberto"
            };
            chamados.Add(chamado);
            return Created("", chamado);
        }

        [HttpPut("{id}")]
        public IActionResult AtualizarChamado(int id, [FromBody] ChamdadoDto atualizadoChamado)
        {
            var chamado = chamados.FirstOrDefault(c => c.Id == id);
            if (chamado == null)
            {
                return NotFound();
            }
            chamado.Titulo = atualizadoChamado.Titulo;
            chamado.Descricao = atualizadoChamado.Descricao;
            
            return NoContent();
        }
        [HttpPut("status/{id}")]
        public IActionResult AtualizarStatusChamado(int id)
        {
            var chamado = chamados.FirstOrDefault(c => c.Id == id);
            if (chamado == null)
            {
                return NotFound();
            }
            chamado.Status ="Fechado";
            return Ok(chamado );
        }

        [HttpDelete("{id}")]
        public IActionResult DeletarChamado(int id)
        {
            var chamado = chamados.FirstOrDefault(c => c.Id == id);
            if (chamado == null)
            {
                return NotFound();
            }
            chamados.Remove(chamado);
            return NoContent();
        }

    }
}
