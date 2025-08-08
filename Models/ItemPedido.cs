using System.ComponentModel.DataAnnotations;

namespace GerenciamentoPedidos.Models
{
    public class ItemPedido
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "O produto é obrigatório.")]
        public Produto Produto { get; set; } = new();
        
        [Required(ErrorMessage = "A quantidade é obrigatória.")]
        [Range(1, 100, ErrorMessage = "A quantidade deve ser no mínimo 1 e no máximo 100.")]
        public int Quantidade { get; set; }
        
        public decimal Subtotal => Produto?.Preco * Quantidade ?? 0;
    }
}

