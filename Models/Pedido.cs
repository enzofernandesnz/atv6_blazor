using System.ComponentModel.DataAnnotations;

namespace GerenciamentoPedidos.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "O cliente é obrigatório.")]
        public Cliente Cliente { get; set; } = new();
        
        public DateTime DataPedido { get; set; } = DateTime.Now;
        
        public List<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
        
        public decimal Total => Itens?.Sum(item => item.Subtotal) ?? 0;
        
        [Required(ErrorMessage = "O status é obrigatório.")]
        [StringLength(20, ErrorMessage = "O status deve ter no máximo 20 caracteres.")]
        public string Status { get; set; } = "Pendente";
    }
}

