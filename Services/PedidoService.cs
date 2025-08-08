using GerenciamentoPedidos.Models;

namespace GerenciamentoPedidos.Services
{
    public class PedidoService
    {
        private readonly List<Pedido> _pedidos = new();
        private readonly ClienteService _clienteService;
        private readonly ProdutoService _produtoService;
        private int _nextId = 1;
        private int _nextItemId = 1;

        public PedidoService(ClienteService clienteService, ProdutoService produtoService)
        {
            _clienteService = clienteService;
            _produtoService = produtoService;
            
            // Popular com dados de exemplo para facilitar os testes
            InicializarDadosExemplo();
        }

        private async void InicializarDadosExemplo()
        {
            var clientes = await _clienteService.ObterTodosClientesAsync();
            var produtos = await _produtoService.ObterTodosProdutosAsync();

            if (clientes.Any() && produtos.Any())
            {
                _pedidos.AddRange(new[]
                {
                    new Pedido
                    {
                        Id = _nextId++,
                        Cliente = clientes[0],
                        DataPedido = DateTime.Now.AddDays(-5),
                        Status = "Concluído",
                        Itens = new List<ItemPedido>
                        {
                            new ItemPedido { Id = _nextItemId++, Produto = produtos[0], Quantidade = 1 },
                            new ItemPedido { Id = _nextItemId++, Produto = produtos[1], Quantidade = 2 }
                        }
                    },
                    new Pedido
                    {
                        Id = _nextId++,
                        Cliente = clientes[1],
                        DataPedido = DateTime.Now.AddDays(-3),
                        Status = "Processando",
                        Itens = new List<ItemPedido>
                        {
                            new ItemPedido { Id = _nextItemId++, Produto = produtos[2], Quantidade = 1 },
                            new ItemPedido { Id = _nextItemId++, Produto = produtos[3], Quantidade = 1 }
                        }
                    },
                    new Pedido
                    {
                        Id = _nextId++,
                        Cliente = clientes[2],
                        DataPedido = DateTime.Now.AddDays(-1),
                        Status = "Pendente",
                        Itens = new List<ItemPedido>
                        {
                            new ItemPedido { Id = _nextItemId++, Produto = produtos[4], Quantidade = 1 }
                        }
                    }
                });
            }
        }

        public Task<List<Pedido>> ObterTodosPedidosAsync()
        {
            return Task.FromResult(_pedidos.OrderByDescending(p => p.DataPedido).ToList());
        }

        public Task<Pedido?> ObterPedidoPorIdAsync(int id)
        {
            var pedido = _pedidos.FirstOrDefault(p => p.Id == id);
            return Task.FromResult(pedido);
        }

        public Task SalvarPedidoAsync(Pedido pedido)
        {
            if (pedido.Id == 0)
            {
                // Novo Pedido
                pedido.Id = _nextId++;
                pedido.DataPedido = DateTime.Now;
                
                // Atribuir IDs aos itens se necessário
                foreach (var item in pedido.Itens.Where(i => i.Id == 0))
                {
                    item.Id = _nextItemId++;
                }
                
                _pedidos.Add(pedido);
            }
            else
            {
                // Edição de Pedido
                var pedidoExistente = _pedidos.FirstOrDefault(p => p.Id == pedido.Id);
                if (pedidoExistente != null)
                {
                    // Atualizar as propriedades
                    pedidoExistente.Cliente = pedido.Cliente;
                    pedidoExistente.Status = pedido.Status;
                    
                    // Atribuir IDs aos novos itens
                    foreach (var item in pedido.Itens.Where(i => i.Id == 0))
                    {
                        item.Id = _nextItemId++;
                    }
                    
                    pedidoExistente.Itens = pedido.Itens;
                }
            }
            return Task.CompletedTask;
        }

        public Task RemoverPedidoAsync(int id)
        {
            var pedido = _pedidos.FirstOrDefault(p => p.Id == id);
            if (pedido != null)
            {
                _pedidos.Remove(pedido);
            }
            return Task.CompletedTask;
        }

        public Task<List<Pedido>> FiltrarPedidosAsync(string? status = null, int? clienteId = null, int pagina = 1, int itensPorPagina = 10)
        {
            var query = _pedidos.AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(p => p.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
            }

            if (clienteId.HasValue)
            {
                query = query.Where(p => p.Cliente.Id == clienteId.Value);
            }

            var pedidosFiltrados = query
                .OrderByDescending(p => p.DataPedido)
                .Skip((pagina - 1) * itensPorPagina)
                .Take(itensPorPagina)
                .ToList();

            return Task.FromResult(pedidosFiltrados);
        }

        public Task<int> ContarPedidosAsync(string? status = null, int? clienteId = null)
        {
            var query = _pedidos.AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(p => p.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
            }

            if (clienteId.HasValue)
            {
                query = query.Where(p => p.Cliente.Id == clienteId.Value);
            }

            return Task.FromResult(query.Count());
        }

        public Task<List<string>> ObterStatusDisponiveisAsync()
        {
            var status = new List<string> { "Pendente", "Processando", "Concluído", "Cancelado" };
            return Task.FromResult(status);
        }
    }
}

