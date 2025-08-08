using GerenciamentoPedidos.Models;

namespace GerenciamentoPedidos.Services
{
    public class ProdutoService
    {
        private readonly List<Produto> _produtos = new();

        public ProdutoService()
        {
            // Lista pré-definida de produtos
            _produtos.AddRange(new[]
            {
                new Produto { Id = 1, Nome = "Notebook Dell Inspiron", Preco = 2500.00m, Categoria = "Eletrônicos" },
                new Produto { Id = 2, Nome = "Mouse Logitech MX Master", Preco = 350.00m, Categoria = "Periféricos" },
                new Produto { Id = 3, Nome = "Teclado Mecânico Corsair", Preco = 450.00m, Categoria = "Periféricos" },
                new Produto { Id = 4, Nome = "Monitor LG 24 polegadas", Preco = 800.00m, Categoria = "Monitores" },
                new Produto { Id = 5, Nome = "Smartphone Samsung Galaxy", Preco = 1200.00m, Categoria = "Eletrônicos" },
                new Produto { Id = 6, Nome = "Tablet iPad Air", Preco = 3000.00m, Categoria = "Eletrônicos" },
                new Produto { Id = 7, Nome = "Fone de Ouvido Sony", Preco = 250.00m, Categoria = "Áudio" },
                new Produto { Id = 8, Nome = "Webcam Logitech C920", Preco = 400.00m, Categoria = "Periféricos" },
                new Produto { Id = 9, Nome = "SSD Samsung 1TB", Preco = 600.00m, Categoria = "Armazenamento" },
                new Produto { Id = 10, Nome = "Placa de Vídeo RTX 4060", Preco = 2200.00m, Categoria = "Hardware" }
            });
        }

        public Task<List<Produto>> ObterTodosProdutosAsync()
        {
            return Task.FromResult(_produtos.OrderBy(p => p.Nome).ToList());
        }

        public Task<Produto?> ObterProdutoPorIdAsync(int id)
        {
            var produto = _produtos.FirstOrDefault(p => p.Id == id);
            return Task.FromResult(produto);
        }

        public Task<List<Produto>> ObterProdutosPorCategoriaAsync(string categoria)
        {
            var produtos = _produtos.Where(p => p.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase)).ToList();
            return Task.FromResult(produtos);
        }

        public Task<List<string>> ObterCategoriasAsync()
        {
            var categorias = _produtos.Select(p => p.Categoria).Distinct().OrderBy(c => c).ToList();
            return Task.FromResult(categorias);
        }
    }
}

