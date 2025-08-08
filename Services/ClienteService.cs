using GerenciamentoPedidos.Models;

namespace GerenciamentoPedidos.Services
{
    public class ClienteService
    {
        private readonly List<Cliente> _clientes = new();
        private int _nextId = 1;

        public ClienteService()
        {
            // Popular com dados de exemplo
            _clientes.AddRange(new[]
            {
                new Cliente { Id = _nextId++, Nome = "João Silva", Email = "joao.silva@email.com" },
                new Cliente { Id = _nextId++, Nome = "Maria Santos", Email = "maria.santos@email.com" },
                new Cliente { Id = _nextId++, Nome = "Pedro Oliveira", Email = "pedro.oliveira@email.com" },
                new Cliente { Id = _nextId++, Nome = "Ana Costa", Email = "ana.costa@email.com" },
                new Cliente { Id = _nextId++, Nome = "Carlos Ferreira", Email = "carlos.ferreira@email.com" }
            });
        }

        public Task<List<Cliente>> ObterTodosClientesAsync()
        {
            return Task.FromResult(_clientes.OrderBy(c => c.Nome).ToList());
        }

        public Task<Cliente?> ObterClientePorIdAsync(int id)
        {
            var cliente = _clientes.FirstOrDefault(c => c.Id == id);
            return Task.FromResult(cliente);
        }

        public Task AdicionarClienteAsync(Cliente cliente)
        {
            cliente.Id = _nextId++;
            _clientes.Add(cliente);
            return Task.CompletedTask;
        }

        public Task AtualizarClienteAsync(Cliente cliente)
        {
            var clienteExistente = _clientes.FirstOrDefault(c => c.Id == cliente.Id);
            if (clienteExistente != null)
            {
                clienteExistente.Nome = cliente.Nome;
                clienteExistente.Email = cliente.Email;
            }
            return Task.CompletedTask;
        }

        public Task RemoverClienteAsync(int id)
        {
            var cliente = _clientes.FirstOrDefault(c => c.Id == id);
            if (cliente != null)
            {
                _clientes.Remove(cliente);
            }
            return Task.CompletedTask;
        }
    }
}

