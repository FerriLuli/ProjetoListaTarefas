using lista_backend.Data;
using lista_backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace lista_backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TarefasController : ControllerBase
    {
        private readonly ListaDbContext _listaDbContext;

        public TarefasController(ListaDbContext listaDbContext)
        {
            _listaDbContext = listaDbContext;
        }

        [HttpPost]
        public async Task<IActionResult> AddTarefa([FromBody] Tarefa tarefa)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _listaDbContext.Tarefas.Add(tarefa);
            await _listaDbContext.SaveChangesAsync();
            return Created("Tarefa criada com sucesso", tarefa);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tarefa>>> GetTarefas()
        {
            var tarefas = await _listaDbContext.Tarefas.Include(t => t.Categoria).ToListAsync();
            return Ok(tarefas);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Tarefa>> GetTarefa(int id)
        {
            var tarefa = await _listaDbContext.Tarefas.FindAsync(id);

            if (tarefa == null)
            {
               return NotFound("Id de tarefa não encontrado!!!");
            }
            return Ok(tarefa);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdTarefa(int id, [FromBody] Tarefa tarefaAtt)
        {
            var tarefaAnt = await _listaDbContext.Tarefas.FindAsync(id);

            if (tarefaAnt == null)
            {
                return NotFound("Id de tarefa não encontrado!!!");
            }

            _listaDbContext.Tarefas.Entry(tarefaAnt).CurrentValues.SetValues(tarefaAtt);
            await _listaDbContext.SaveChangesAsync();
            return StatusCode(201, tarefaAnt);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DelTarefa(int id)
        {
            var tarefa = await _listaDbContext.Tarefas.FindAsync(id);

            if (tarefa == null)
            {
               return NotFound("Id de tarefa não encontrado!!!");
            }

            _listaDbContext.Tarefas.Remove(tarefa);
            await _listaDbContext.SaveChangesAsync();
            return Ok(tarefa);
        }
    }
}