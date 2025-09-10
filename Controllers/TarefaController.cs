using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiServico.Controllers
{
    [Route("api/Tarefa")]
    [ApiController]
    public class TarefaController : ControllerBase
    {
        private static List<Tarefa> tarefas = new List<Tarefa>()
        {
            new Tarefa { Id = 1, Descricao = "Finalizar relatório", DataAbertura = DateOnly.FromDateTime(DateTime.Now), Fechamento = DateOnly.FromDateTime(DateTime.Now.AddDays(2)), Status = "Aberto" },
            new Tarefa { Id = 2, Descricao = "Reunião com equipe", DataAbertura = DateOnly.FromDateTime(DateTime.Now), Fechamento = DateOnly.FromDateTime(DateTime.Now.AddDays(1)), Status = "Em andamento" },
            new Tarefa { Id = 3, Descricao = "Atualizar site", DataAbertura = DateOnly.FromDateTime(DateTime.Now), Fechamento = DateOnly.FromDateTime(DateTime.Now.AddDays(5)), Status = "Fechado" },
            new Tarefa { Id = 4, Descricao = "Planejar evento", DataAbertura = DateOnly.FromDateTime(DateTime.Now), Fechamento = DateOnly.FromDateTime(DateTime.Now.AddDays(10)), Status = "Aberto" },

        };
        private static int proximoId = 5;
        [HttpGet]
        public IActionResult BuscarTodos()
        {
            return Ok(tarefas);
        }
        [HttpPost]
        public IActionResult CriarTarefa([FromBody] Tarefa novaTarefa)
        {
            novaTarefa.Id = proximoId++;
            novaTarefa.Status = "Aberto";
            tarefas.Add(novaTarefa);
            return Created("", novaTarefa);
        }
    }
}
