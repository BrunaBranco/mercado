using System.Text.Json;
using TesteMercado_livre.Models;

namespace TesteMercado_livre.Services
{
    public class ServicoProduto : IServicoProduto
    {
        private readonly string _caminhoDados;
        private readonly ILogger<ServicoProduto> _logger;
        private List<Produto> _produtos = new List<Produto>();

        public ServicoProduto(ILogger<ServicoProduto> logger, IWebHostEnvironment environment)
        {
            _logger = logger;
            _caminhoDados = Path.Combine(environment.ContentRootPath, "Data", "produtos.json");
            CarregarProdutosAsync().Wait();
        }

        private async Task CarregarProdutosAsync()
        {
            try
            {
                if (File.Exists(_caminhoDados))
                {
                    var json = await File.ReadAllTextAsync(_caminhoDados);
                    _produtos = JsonSerializer.Deserialize<List<Produto>>(json) ?? new List<Produto>();
                }
                else
                {
                    await CriarDadosExemploAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao carregar produtos do arquivo JSON");
                _produtos = new List<Produto>();
            }
        }

        private async Task SalvarProdutosAsync()
        {
            try
            {
                var directory = Path.GetDirectoryName(_caminhoDados);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory!);
                }

                var json = JsonSerializer.Serialize(_produtos, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                await File.WriteAllTextAsync(_caminhoDados, json);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao salvar produtos no arquivo JSON");
                throw;
            }
        }

        private async Task CriarDadosExemploAsync()
        {
            _produtos = new List<Produto>();

            await SalvarProdutosAsync();
        }

        public async Task<Produto?> ObterProdutoPorIdAsync(string id)
        {
            return await Task.FromResult(_produtos.FirstOrDefault(p => p.Id == id && p.Ativo));
        }

        public async Task<List<Produto>> ObterTodosProdutosAsync()
        {
            return await Task.FromResult(_produtos.Where(p => p.Ativo).ToList());
        }

        public async Task<List<Produto>> ObterProdutosPorCategoriaAsync(string categoriaId)
        {
            return await Task.FromResult(_produtos.Where(p => p.CategoriaId == categoriaId && p.Ativo).ToList());
        }

        public async Task<List<Produto>> ObterProdutosRelacionadosAsync(string produtoId, int limite = 5)
        {
            var produto = await ObterProdutoPorIdAsync(produtoId);
            if (produto == null) return new List<Produto>();

            return await Task.FromResult(_produtos
                .Where(p => p.CategoriaId == produto.CategoriaId && p.Id != produtoId && p.Ativo)
                .Take(limite)
                .ToList());
        }

        public async Task<List<Produto>> ObterProdutosRecomendadosAsync(int limite = 10)
        {
            return await Task.FromResult(_produtos
                .Where(p => p.Ativo)
                .OrderByDescending(p => p.Avaliacao)
                .ThenByDescending(p => p.QuantidadeAvaliacoes)
                .Take(limite)
                .ToList());
        }

        public async Task<Produto> CriarProdutoAsync(Produto produto)
        {
            produto.Id = Guid.NewGuid().ToString();
            produto.DataCriacao = DateTime.Now;
            produto.DataAtualizacao = DateTime.Now;
            
            _produtos.Add(produto);
            await SalvarProdutosAsync();
            
            return produto;
        }

        public async Task<Produto> AtualizarProdutoAsync(Produto produto)
        {
            var produtoExistente = _produtos.FirstOrDefault(p => p.Id == produto.Id);
            if (produtoExistente == null)
                throw new ArgumentException("Produto não encontrado");

            produto.DataAtualizacao = DateTime.Now;
            var indice = _produtos.IndexOf(produtoExistente);
            _produtos[indice] = produto;
            
            await SalvarProdutosAsync();
            return produto;
        }

        public async Task<bool> ExcluirProdutoAsync(string id)
        {
            var produto = _produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null) return false;

            produto.Ativo = false;
            produto.DataAtualizacao = DateTime.Now;
            
            await SalvarProdutosAsync();
            return true;
        }
    }
}