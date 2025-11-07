namespace TesteMercado_livre.Models
{
    public class Vendedor
    {
        public string Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public string UrlLogo { get; set; }
        public double Avaliacao { get; set; }
        public int TotalVendas { get; set; }
        public int TotalProdutos { get; set; }
        public string Localizacao { get; set; }
        public bool Verificado { get; set; }
        public bool Ativo { get; set; }
    }
}
