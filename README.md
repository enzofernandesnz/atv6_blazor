# Sistema de Gerenciamento de Pedidos - Blazor

## 📋 Descrição

Sistema completo de gerenciamento de pedidos desenvolvido em Blazor Server como atividade prática de Blazor avançado. O sistema implementa comunicação complexa entre componentes, validação de formulários, otimização do ciclo de vida e boas práticas de arquitetura.

## 🚀 Funcionalidades

### Principais
- ✅ Gerenciamento completo de pedidos (CRUD)
- ✅ Gestão de clientes e produtos
- ✅ Adição/remoção de itens em pedidos
- ✅ Cálculo automático de totais
- ✅ Filtros por status e cliente
- ✅ Paginação de resultados

### Recursos Avançados
- ✅ Comunicação bidirecional entre componentes
- ✅ Validação de formulários com DataAnnotations
- ✅ Sistema de notificações em tempo real
- ✅ Modal de confirmação reutilizável
- ✅ Otimização de performance com ShouldRender
- ✅ Injeção de dependência

## 🏗️ Arquitetura

```
GerenciamentoPedidos/
├── Components/
│   ├── Layout/
│   │   ├── MainLayout.razor
│   │   ├── NavMenu.razor
│   │   ├── NotificationDisplay.razor
│   │   └── ConfirmacaoModal.razor
│   ├── Pages/
│   │   ├── Home.razor
│   │   └── GerenciarPedidos.razor
│   └── Shared/
│       ├── CardPedido.razor
│       ├── FormularioPedido.razor
│       ├── ListaItensPedido.razor
│       └── FormularioItemPedido.razor
├── Models/
│   ├── Cliente.cs
│   ├── Produto.cs
│   ├── ItemPedido.cs
│   └── Pedido.cs
├── Services/
│   ├── ClienteService.cs
│   ├── ProdutoService.cs
│   ├── PedidoService.cs
│   └── NotificationService.cs
└── Program.cs
```

## 🛠️ Tecnologias Utilizadas

- **.NET 8.0**
- **Blazor Server**
- **Bootstrap 5** (para estilização)
- **Bootstrap Icons** (para ícones)

## 📦 Pré-requisitos

- .NET 8.0 SDK ou superior
- Navegador web moderno

## 🚀 Como Executar

### 1. Clone ou baixe o projeto
```bash
# Se usando Git
git clone <url-do-repositorio>
cd GerenciamentoPedidos

# Ou extraia o arquivo ZIP para uma pasta
```

### 2. Restaure as dependências
```bash
dotnet restore
```

### 3. Compile o projeto
```bash
dotnet build
```

### 4. Execute a aplicação
```bash
dotnet run
```

### 5. Acesse no navegador
```
http://localhost:5000
```
ou
```
https://localhost:5001
```

## 🎯 Como Usar

### Página Inicial
- Acesse a página inicial para ver uma visão geral do sistema
- Clique em "Gerenciar Pedidos" para acessar a funcionalidade principal

### Gerenciamento de Pedidos

#### Criar Novo Pedido
1. Clique em "Novo Pedido"
2. Selecione um cliente
3. Clique em "Adicionar Item"
4. Escolha um produto e defina a quantidade
5. Clique em "Adicionar" para adicionar o item
6. Repita para adicionar mais itens
7. Clique em "Criar Pedido" para finalizar

#### Filtrar Pedidos
- Use os filtros por Status e Cliente
- Ajuste a quantidade de itens por página
- Clique em "Limpar" para remover todos os filtros

#### Editar Pedido
- Clique no botão "Editar" de qualquer pedido
- Modifique as informações necessárias
- Clique em "Salvar Alterações"

#### Remover Pedido
- Clique no botão "Remover" de qualquer pedido
- Confirme a remoção no modal que aparece

## 📊 Dados de Exemplo

### Clientes Pré-cadastrados
- João Silva (joao.silva@email.com)
- Maria Santos (maria.santos@email.com)
- Pedro Oliveira (pedro.oliveira@email.com)
- Ana Costa (ana.costa@email.com)
- Carlos Ferreira (carlos.ferreira@email.com)

### Produtos Disponíveis
- Notebook Dell Inspiron - R$ 2.500,00
- Mouse Logitech MX Master - R$ 350,00
- Teclado Mecânico Corsair - R$ 450,00
- Monitor LG 24 polegadas - R$ 800,00
- Smartphone Samsung Galaxy - R$ 1.200,00
- Tablet iPad Air - R$ 3.000,00
- Fone de Ouvido Sony - R$ 250,00
- Webcam Logitech C920 - R$ 400,00
- SSD Samsung 1TB - R$ 600,00
- Placa de Vídeo RTX 4060 - R$ 2.200,00

## 🧪 Testes

Para executar os testes manuais, siga o roteiro no arquivo `RELATORIO_TESTES.md`.

## 📚 Conceitos Implementados

### Comunicação entre Componentes
- **[Parameter]**: Para passar dados de pai para filho
- **EventCallback**: Para eventos de filho para pai
- **Comunicação multinível**: GerenciarPedidos ↔ FormularioPedido ↔ ListaItensPedido ↔ FormularioItemPedido

### Ciclo de Vida
- **OnInitializedAsync**: Carregamento inicial de dados
- **OnAfterRenderAsync**: Lógica pós-renderização
- **OnParametersSetAsync**: Reação a mudanças de parâmetros
- **ShouldRender**: Otimização de performance

### Validação
- **DataAnnotations**: Validações declarativas nos modelos
- **EditForm**: Formulários com validação automática
- **DataAnnotationsValidator**: Validador automático
- **ValidationMessage**: Exibição de mensagens de erro

### Injeção de Dependência
- **Singleton**: Para serviços de dados em memória
- **Registro no Program.cs**: Configuração centralizada
- **@inject**: Injeção em componentes

## 🔧 Personalização

### Adicionar Novos Produtos
Edite o arquivo `Services/ProdutoService.cs` e adicione novos produtos na lista.

### Adicionar Novos Clientes
Edite o arquivo `Services/ClienteService.cs` e adicione novos clientes na lista.

### Modificar Estilos
Os estilos utilizam Bootstrap 5. Modifique as classes CSS nos componentes conforme necessário.

## 📝 Notas Técnicas

- **Persistência**: Os dados são armazenados em memória. Reiniciar a aplicação restaura os dados iniciais.
- **Validação**: Todas as validações são feitas no lado cliente e servidor.
- **Performance**: Componentes otimizados com ShouldRender para evitar renderizações desnecessárias.
- **Responsividade**: Interface adaptável para desktop e mobile.

## 👨‍💻 Desenvolvido por

Atividade prática de Blazor avançado - Sistema de Gerenciamento de Pedidos

**Data**: Agosto de 2025  
**Tecnologia**: Blazor Server (.NET 8.0)  
**Status**: ✅ Completo e testado

