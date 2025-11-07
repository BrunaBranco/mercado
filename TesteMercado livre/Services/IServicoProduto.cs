using TesteMercado_livre.Models;

namespace TesteMercado_livre.Services
{
    public interface IServicoProduto
    {
        Task<Produto?> ObterProdutoPorIdAsync(string id);
        Task<List<Produto>> ObterTodosProdutosAsync();
        Task<List<Produto>> ObterProdutosPorCategoriaAsync(string categoriaId);
        Task<List<Produto>> ObterProdutosRelacionadosAsync(string produtoId, int limite = 5);
        Task<List<Produto>> ObterProdutosRecomendadosAsync(int limite = 10);
        Task<Produto> CriarProdutoAsync(Produto produto);
        Task<Produto> AtualizarProdutoAsync(Produto produto);
        Task<bool> ExcluirProdutoAsync(string id);
    }
}
