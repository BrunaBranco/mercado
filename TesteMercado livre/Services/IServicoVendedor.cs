using TesteMercado_livre.Models;

namespace TesteMercado_livre.Services
{
    public interface IServicoVendedor
    {
        Task<Vendedor?> ObterVendedorPorIdAsync(string id);
        Task<List<Vendedor>> ObterTodosVendedoresAsync();
        Task<Vendedor> CriarVendedorAsync(Vendedor vendedor);
    }
}
