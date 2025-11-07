namespace TesteMercado_livre.Models
{
    public class Categoria
    {
        public string Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public string? CategoriaPaiId { get; set; }
        public string UrlImagem { get; set; }
        public bool Ativo { get; set; }
    }
}
