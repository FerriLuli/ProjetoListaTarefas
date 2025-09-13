using lista_backend.Data;
using lista_backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace lista_backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly ListaDbContext _listaDbContext;

        public CategoriasController(ListaDbContext listaDbContext)
        {
            _listaDbContext = listaDbContext;
        }

        [HttpPost]
        public async Task<IActionResult> AddCategoria([FromBody] Categoria categoria)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _listaDbContext.Categorias.Add(categoria);
            await _listaDbContext.SaveChangesAsync();
            return Created("Categoria criada com sucesso", categoria);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Categoria>>> GetCategorias()
        {
            var categorias = await _listaDbContext.Categorias.ToListAsync();
            return Ok(categorias);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Categoria>> GetCategoria(int id)
        {
            var categoria = await _listaDbContext.Categorias.FindAsync(id);

            if (categoria == null)
            {
               return NotFound("Id de categoria não encontrado!!!");
            }
            return Ok(categoria);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdCategoria(int id, [FromBody] Categoria categoriaAtt)
        {
            var categoriaAnt = await _listaDbContext.Categorias.FindAsync(id);

            if (categoriaAnt == null)
            {
                return NotFound("Id de categoria não encontrado!!!");
            }

            _listaDbContext.Categorias.Entry(categoriaAnt).CurrentValues.SetValues(categoriaAtt);
            await _listaDbContext.SaveChangesAsync();
            return StatusCode(201, categoriaAnt);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DelCategoria(int id)
        {
            var categoria = await _listaDbContext.Categorias.FindAsync(id);

            if (categoria == null)
            {
               return NotFound("Id de categoria não encontrado!!!");
            }

            _listaDbContext.Categorias.Remove(categoria);
            await _listaDbContext.SaveChangesAsync();
            return Ok(categoria);
        }
    }
}