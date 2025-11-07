using System.ComponentModel.DataAnnotations;

namespace TesteMercado_livre.Models
{
    public class Produto
    {
        public string Id { get; set; }
        
        [Required]
        public string Titulo { get; set; }
        
        [Required]
        public string Descricao { get; set; }
        
        [Required]
        public decimal Preco { get; set; }
        
        public decimal? PrecoOriginal { get; set; }
        
        public int PorcentagemDesconto { get; set; }
        
        [Required]
        public string CategoriaId { get; set; }
        
        [Required]
        public string VendedorId { get; set; }
        
        public List<string> Imagens { get; set; }
        
        public int Estoque { get; set; }
        
        public bool EhNovo { get; set; }
        
        public bool FreteGratis { get; set; }
        
        public double Avaliacao { get; set; }
        
        public int QuantidadeAvaliacoes { get; set; }
        
        public List<AtributoProduto> Atributos { get; set; }
        
        public List<string> Tags { get; set; }
        
        public DateTime DataCriacao { get; set; }
        
        public DateTime DataAtualizacao { get; set; }
        
        public bool Ativo { get; set; }
    }
}
