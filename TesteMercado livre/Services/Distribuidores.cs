using System.Text.Json;
using TesteMercado_livre.Models;

namespace TesteMercado_livre.Services
{
    public class Distribuidores : IServicoVendedor
    {
        private readonly string _caminhoDados;
        private readonly ILogger<Distribuidores> _logger;
        private List<Vendedor> _vendedores = new List<Vendedor>();

        public Distribuidores(ILogger<Distribuidores> logger, IWebHostEnvironment environment)
        {
            _logger = logger;
            _caminhoDados = Path.Combine(environment.ContentRootPath, "Data", "vendedores.json");
            CarregarVendedoresAsync().Wait();
        }

        private async Task CarregarVendedoresAsync()
        {
            try
            {
                if (File.Exists(_caminhoDados))
                {
                    var json = await File.ReadAllTextAsync(_caminhoDados);
                    _vendedores = JsonSerializer.Deserialize<List<Vendedor>>(json) ?? new List<Vendedor>();
                }
                else
                {
                    await CriarDadosExemploAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao carregar vendedores do arquivo JSON");
                _vendedores = new List<Vendedor>();
            }
        }

        private async Task SalvarVendedoresAsync()
        {
            try
            {
                var directory = Path.GetDirectoryName(_caminhoDados);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory!);
                }

                var json = JsonSerializer.Serialize(_vendedores, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                await File.WriteAllTextAsync(_caminhoDados, json);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao salvar vendedores no arquivo JSON");
                throw;
            }
        }

        private async Task CriarDadosExemploAsync()
        {
            //distribuidores 'autorizados' pre definidos
            _vendedores = new List<Vendedor>
            {
                new Vendedor
                {
                    Id = "1",
                    Nome = "Apple Store Oficial",
                    Descricao = "Loja oficial da Apple no Brasil",
                    UrlLogo = "https://example.com/apple-logo.jpg",
                    Avaliacao = 4.9,
                    TotalVendas = 50000,
                    TotalProdutos = 150,
                    Localizacao = "São Paulo, SP",
                    Verificado = true,
                    Ativo = true
                },
                new Vendedor
                {
                    Id = "2",
                    Nome = "Samsung Brasil",
                    Descricao = "Loja oficial da Samsung no Brasil",
                    UrlLogo = "https://example.com/samsung-logo.jpg",
                    Avaliacao = 4.8,
                    TotalVendas = 45000,
                    TotalProdutos = 200,
                    Localizacao = "Rio de Janeiro, RJ",
                    Verificado = true,
                    Ativo = true
                },
                new Vendedor
                {
                    Id = "3",
                    Nome = "TechStore Premium",
                    Descricao = "Especializada em eletrônicos premium",
                    UrlLogo = "https://example.com/techstore-logo.jpg",
                    Avaliacao = 4.7,
                    TotalVendas = 25000,
                    TotalProdutos = 300,
                    Localizacao = "Belo Horizonte, MG",
                    Verificado = true,
                    Ativo = true
                }
            };

            await SalvarVendedoresAsync();
        }

        public async Task<Vendedor?> ObterVendedorPorIdAsync(string id)
        {
            return await Task.FromResult(_vendedores.FirstOrDefault(s => s.Id == id && s.Ativo));
        }

        public async Task<List<Vendedor>> ObterTodosVendedoresAsync()
        {
            return await Task.FromResult(_vendedores.Where(s => s.Ativo).ToList());
        }

        public async Task<Vendedor> CriarVendedorAsync(Vendedor vendedor)
        {
            vendedor.Id = (_vendedores.Count + 1).ToString();
            _vendedores.Add(vendedor);
            await SalvarVendedoresAsync();
            return vendedor;
        }
    }
}