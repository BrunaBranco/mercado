using System.Text.Json;
using TesteMercado_livre.Models;

namespace TesteMercado_livre.Services
{
    public class ServicoCategoria : IServicoCategoria
    {
        private readonly string _caminhoDados;
        private readonly ILogger<ServicoCategoria> _logger;
        private List<Categoria> _categorias = new List<Categoria>();

        public ServicoCategoria(ILogger<ServicoCategoria> logger, IWebHostEnvironment environment)
        {
            _logger = logger;
            _caminhoDados = Path.Combine(environment.ContentRootPath, "Data", "categorias.json");
            CarregarCategoriasAsync().Wait();
        }

        private async Task CarregarCategoriasAsync()
        {
            try
            {
                if (File.Exists(_caminhoDados))
                {
                    var json = await File.ReadAllTextAsync(_caminhoDados);
                    _categorias = JsonSerializer.Deserialize<List<Categoria>>(json) ?? new List<Categoria>();
                }
                else
                {
                    await CriarDadosExemploAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao carregar categorias do arquivo JSON");
                _categorias = new List<Categoria>();
            }
        }

        private async Task SalvarCategoriasAsync()
        {
            try
            {
                var directory = Path.GetDirectoryName(_caminhoDados);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory!);
                }

                var json = JsonSerializer.Serialize(_categorias, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                await File.WriteAllTextAsync(_caminhoDados, json);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao salvar categorias no arquivo JSON");
                throw;
            }
        }

        private async Task CriarDadosExemploAsync()
        {
            //categorias pre definidas

            _categorias = new List<Categoria>
            {
                new Categoria
                {
                    Id = "1",
                    Nome = "Celulares e Smartphones",
                    Descricao = "Smartphones, acessórios e telefones celulares",
                    UrlImagem = "",
                    Ativo = true
                },
                new Categoria
                {
                    Id = "2",
                    Nome = "Eletrônicos, Áudio e Vídeo",
                    Descricao = "Eletrônicos, áudio, vídeo e acessórios",
                    UrlImagem = "",
                    Ativo = true
                },
                new Categoria
                {
                    Id = "3",
                    Nome = "Informática",
                    Descricao = "Computadores, notebooks, tablets e acessórios",
                    UrlImagem = "",
                    Ativo = true
                }
            };

            await SalvarCategoriasAsync();
        }

        public async Task<Categoria?> ObterCategoriaPorIdAsync(string id)
        {
            return await Task.FromResult(_categorias.FirstOrDefault(c => c.Id == id && c.Ativo));
        }

        public async Task<List<Categoria>> ObterTodasCategoriasAsync()
        {
            return await Task.FromResult(_categorias.Where(c => c.Ativo).ToList());
        }

        public async Task<Categoria> CriarCategoriaAsync(Categoria categoria)
        {
            categoria.Id = (_categorias.Count + 1).ToString();
            _categorias.Add(categoria);
            await SalvarCategoriasAsync();
            return categoria;
        }
    }
}