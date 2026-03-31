using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinhaAPI.Contex;
using MinhaAPI.Models;

namespace MinhaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CategoriasController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet("produtos")]
        public ActionResult<IEnumerable<Categoria>> GetCategoriasProdutos()
        {
            return _context.Categorias.AsNoTracking().Include(p => p.Produtos).ToList();
        }

        [HttpGet]
        public ActionResult<IEnumerable<Categoria>> Get()
        {
            return Ok(_context.Categorias.AsNoTracking().ToList());
        }

        [HttpGet("{id:int}", Name = "ObterCategoria")]
        public ActionResult<Categoria> Get(int id)
        {
            var categoria = _context.Categorias.AsNoTracking().FirstOrDefault(x => x.Id == id);
            if (categoria == null)
            {
                return NotFound("Categoria não encontrada");
            }
            return Ok(categoria);
        }

        [HttpPost]
        public ActionResult Post(Categoria categoria)
        {
            if (categoria is null)
                return BadRequest();

            _context.Categorias.Add(categoria);
            _context.SaveChanges();

            return new CreatedAtRouteResult("ObterCategoria",
                new { id = categoria.Id }, categoria);
        }

        [HttpPut("{id:int}")]
        public ActionResult Put(int id, Categoria categoria)
        {
            if (id != categoria.Id)
                return BadRequest();

            var categoriaBanco = _context.Categorias.FirstOrDefault(x => x.Id == id);

            if (categoriaBanco == null)
                return NotFound("Categoria não encontrada");

            categoriaBanco.Nome = categoria.Nome;
            categoriaBanco.ImageUrl = categoria.ImageUrl;

            _context.Categorias.Update(categoriaBanco);
            _context.SaveChanges();

            return Ok(categoriaBanco);
        }

        [HttpDelete("{id:int}")]
        public ActionResult Delete(int id)
        {
            var categoriaBanco = _context.Categorias.FirstOrDefault(x => x.Id == id);
            if (categoriaBanco == null)
                return NotFound("Categoria não encontrada");
            _context.Categorias.Remove(categoriaBanco);
            _context.SaveChanges();

            return Ok(categoriaBanco);

        }
    }
}
