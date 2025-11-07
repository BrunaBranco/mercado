using Microsoft.AspNetCore.Mvc;
using TesteMercado_livre.Models;
using TesteMercado_livre.Services;

namespace TesteMercado_livre.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        private readonly IServicoProduto _servicoProduto;
        private readonly IServicoCategoria _servicoCategoria;
        private readonly IServicoVendedor _servicoVendedor;
        private readonly ILogger<ProdutosController> _logger;

        public ProdutosController(
            IServicoProduto servicoProduto,
            IServicoCategoria servicoCategoria,
            IServicoVendedor servicoVendedor,
            ILogger<ProdutosController> logger)
        {
            _servicoProduto = servicoProduto;
            _servicoCategoria = servicoCategoria;
            _servicoVendedor = servicoVendedor;
            _logger = logger;
        }

        /// <summary>
        /// Obtém detalhes completos de um produto
        /// </summary>
        /// <param name="id">ID do produto</param>
        /// <returns>Detalhes do produto com categoria, vendedor e produtos relacionados</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<RespostaDetalhesProduto>> ObterDetalhesProduto(string id)
        {
            try
            {
                var produto = await _servicoProduto.ObterProdutoPorIdAsync(id);
                if (produto == null)
                {
                    return NotFound(new { message = "Produto não encontrado" });
                }

                var categoria = await _servicoCategoria.ObterCategoriaPorIdAsync(produto.CategoriaId);
                var vendedor = await _servicoVendedor.ObterVendedorPorIdAsync(produto.VendedorId);
                var produtosRelacionados = await _servicoProduto.ObterProdutosRelacionadosAsync(id, 5);
                var produtosRecomendados = await _servicoProduto.ObterProdutosRecomendadosAsync(10);

                var resposta = new RespostaDetalhesProduto
                {
                    Produto = produto,
                    Categoria = categoria ?? new Categoria(),
                    Vendedor = vendedor ?? new Vendedor(),
                    ProdutosRelacionados = produtosRelacionados,
                    ProdutosRecomendados = produtosRecomendados
                };

                return Ok(resposta);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter detalhes do produto {ProdutoId}", id);
                return StatusCode(500, new { message = "Erro interno do servidor" });
            }
        }

        /// <summary>
        /// Lista todos os produtos
        /// </summary>
        /// <returns>Lista de produtos</returns>
        [HttpGet]
        public async Task<ActionResult<List<Produto>>> ObterTodosProdutos()
        {
            try
            {
                var produtos = await _servicoProduto.ObterTodosProdutosAsync();
                return Ok(produtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar produtos");
                return StatusCode(500, new { message = "Erro interno do servidor" });
            }
        }

        /// <summary>
        /// Lista produtos por categoria
        /// </summary>
        /// <param name="categoriaId">ID da categoria</param>
        /// <returns>Lista de produtos da categoria</returns>
        [HttpGet("categoria/{categoriaId}")]
        public async Task<ActionResult<List<Produto>>> ObterProdutosPorCategoria(string categoriaId)
        {
            try
            {
                var produtos = await _servicoProduto.ObterProdutosPorCategoriaAsync(categoriaId);
                return Ok(produtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar produtos da categoria {CategoriaId}", categoriaId);
                return StatusCode(500, new { message = "Erro interno do servidor" });
            }
        }

        /// <summary>
        /// Cria um novo produto
        /// </summary>
        /// <param name="produto">Dados do produto</param>
        /// <returns>Produto criado</returns>
        [HttpPost]
        public async Task<ActionResult<Produto>> CriarProduto([FromBody] Produto produto)
        {
            try
            {
                // para validar se se os dados sao validos, opção do proprio asp.net core
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var produtoCriado = await _servicoProduto.CriarProdutoAsync(produto);
                return CreatedAtAction(nameof(ObterDetalhesProduto), new { id = produtoCriado.Id }, produtoCriado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar produto");
                return StatusCode(500, new { message = "Erro interno do servidor" });
            }
        }

        /// <summary>
        /// Atualiza um produto existente
        /// </summary>
        /// <param name="id">ID do produto</param>
        /// <param name="produto">Dados atualizados do produto</param>
        /// <returns>Produto atualizado</returns>
        [HttpPut("{id}")]
        public async Task<ActionResult<Produto>> AtualizarProduto(string id, [FromBody] Produto produto)
        {
            try
            {
                if (id != produto.Id)
                {
                    return BadRequest(new { message = "ID do produto não confere" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var produtoAtualizado = await _servicoProduto.AtualizarProdutoAsync(produto);
                return Ok(produtoAtualizado);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar produto {ProdutoId}", id);
                return StatusCode(500, new { message = "Erro interno do servidor" });
            }
        }

        /// <summary>
        /// Remove um produto (soft delete)
        /// </summary>
        /// <param name="id">ID do produto</param>
        /// <returns>Confirmação da remoção</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult> ExcluirProduto(string id)
        {
            try
            {
                var resultado = await _servicoProduto.ExcluirProdutoAsync(id);
                if (!resultado)
                {
                    return NotFound(new { message = "Produto não encontrado" });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao remover produto {ProdutoId}", id);
                return StatusCode(500, new { message = "Erro interno do servidor" });
            }
        }
    }
}