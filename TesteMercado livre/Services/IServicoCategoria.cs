using TesteMercado_livre.Models;

namespace TesteMercado_livre.Services
{
    public interface IServicoCategoria
    {
        Task<Categoria?> ObterCategoriaPorIdAsync(string id);
        Task<List<Categoria>> ObterTodasCategoriasAsync();
        Task<Categoria> CriarCategoriaAsync(Categoria categoria);
    }
}
