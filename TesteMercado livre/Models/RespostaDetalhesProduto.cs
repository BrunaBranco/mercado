namespace TesteMercado_livre.Models
{
    public class RespostaDetalhesProduto
    {
        public Produto Produto { get; set; }
        public Categoria Categoria { get; set; }
        public Vendedor Vendedor { get; set; }
        public List<Produto> ProdutosRelacionados { get; set; }
        public List<Produto> ProdutosRecomendados { get; set; }
    }
}
