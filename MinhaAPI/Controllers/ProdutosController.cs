using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinhaAPI.Contex;
using MinhaAPI.Models;

namespace MinhaAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProdutosController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ProdutosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        /// <summary>
        /// Obtém todos os produtos.
        /// na Route /produtos
        /// </summary>
        /// <returns>Uma lista de produtos.</returns>
        public ActionResult<Produto> GetPrimeiro()
        {
            var produto = _context.Produtos.AsNoTracking().FirstOrDefault();
            if ( produto is null)
            {
                return NotFound();
            }
            return Ok(produto);
        }


        [HttpGet("primeiro")]
        /// <summary>
        /// Obtém todos os produtos.
        /// na Route /produtos
        /// </summary>
        /// <returns>Uma lista de produtos.</returns>
        public ActionResult<IEnumerable<Produto>> Get()
        {
            var produtos = _context.Produtos.AsNoTracking().ToList();
            if (produtos is null)
            {
                return NotFound();
            }
            return Ok(produtos);
        }

        [HttpGet("{id:int}", Name ="ObterProduto")]
        /// <summary>
        /// Route : /produtos/id...
        /// Obtém um produto por ID.
        /// </summary>
        public ActionResult<Produto> Get(int id)
        {
            var produto = _context.Produtos.AsNoTracking().FirstOrDefault(x => x.Id == id);

            if (produto is null)
            {
                return NotFound("Produto não encontrado...");
            }

            return produto;
        }

        [HttpPost]
        /// <summary>
        /// Adiciona um novo produto.
        /// </summary>
        /// <param name="produto">O produto a ser adicionado.</param>
        /// <returns>O resultado da operação.</returns>
        public ActionResult Post(Produto produto) 
        {
            if (produto is null)
            {
                return BadRequest();
            }

            _context.Produtos.Add(produto);
            _context.SaveChanges();

            return new CreatedAtRouteResult("ObterProduto",
                new {id = produto.Id }, produto);
        }

        [HttpPut("{id:int}")]
        public ActionResult Put(int id, Produto prod)
        {
            if(id != prod.Id)
            {
                return BadRequest();
            }
            _context.Entry(prod).State = EntityState.Modified;
            _context.SaveChanges();

            return Ok(prod);
        }

        [HttpDelete("{id:int}")]
        /// <summary>
        /// Aqui a route é somente com delete e o id do produto a ser deletado.
        public ActionResult Delete(int id)
        {
            var produto = _context.Produtos.FirstOrDefault(p => p.Id == id);

            if(produto is null)
            {
                return NotFound("Nenhum Produto Localizado");
            }

            _context.Produtos.Remove(produto);
            _context.SaveChanges();

            return Ok(produto);
        }

    }
}
