using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaEstoque.Api.Data;
using SistemaEstoque.Shared;

namespace SistemaEstoque.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly EstoqueDbContext _context;
    private readonly ILogger<ProdutosController> _logger;

    public ProdutosController(EstoqueDbContext context, ILogger<ProdutosController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Produto>>> GetProdutos()
    {
        _logger.LogInformation("Consultando lista de produtos no banco de dados.");
        var produtos = await _context.Produtos.ToListAsync();
        _logger.LogInformation("Foram encontrados {Count} produtos.", produtos.Count);
        return produtos;
    }

    [HttpPost]
    public async Task<ActionResult<Produto>> PostProduto(Produto produto)
    {
        _logger.LogInformation("Iniciando cadastro de novo produto: {Nome}", produto.Nome);
        
        try
        {
            _context.Produtos.Add(produto);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("Produto {Id} cadastrado com sucesso!", produto.Id);
            return CreatedAtAction(nameof(GetProdutos), new { id = produto.Id }, produto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao tentar cadastrar o produto {Nome}.", produto.Nome);
            return StatusCode(500, "Ocorreu um erro interno ao salvar o produto.");
        }
    }
}
