# TaskManager Async - Projeto Completo Criado

## Resumo

Um projeto console interativo de gerenciador de tarefas em C# que demonstra conceitos avançados de um curso intermediário.

**Localização**: `/sessions/loving-exciting-pascal/mnt/ProjetosCursosDestinodev/projetos-git/gratuitos/csharp-intermediario-linq-generics-async-await/`

**Tamanho Total**: 2.397 linhas de código

---

## Estatísticas por Arquivo

| Arquivo | Linhas | Descrição |
|---------|--------|-----------|
| Program.cs | 575 | Aplicação console interativa com menu e full CRUD |
| Services/RelatorioService.cs | 348 | Serviço de relatórios com LINQ extensivo |
| Services/TarefaService.cs | 324 | Lógica de negócio com eventos |
| Services/JsonRepositorio.cs | 247 | Repositório genérico com persistência JSON |
| Extensions/TarefaExtensions.cs | 229 | Extension methods com pattern matching |
| Extensions/EnumerableExtensions.cs | 182 | Extension methods para IEnumerable |
| README.md | 177 | Documentação completa em português |
| Services/IRepositorio.cs | 65 | Interface genérica |
| .gitignore | 60 | Configuração Git |
| Models/TarefaItem.cs | 72 | Record com propriedades computadas |
| Events/TarefaEventArgs.cs | 44 | EventArgs customizado |
| Models/StatusTarefa.cs | 27 | Enum de status |
| Models/Prioridade.cs | 27 | Enum de prioridade |
| TaskManagerAsync.csproj | 20 | Arquivo de projeto .NET 8.0 |

---

## Estrutura de Pastas

```
TaskManagerAsync/
├── Models/
│   ├── Prioridade.cs          # Enum: Baixa, Media, Alta, Urgente
│   ├── StatusTarefa.cs        # Enum: Pendente, EmAndamento, Concluida, Cancelada
│   └── TarefaItem.cs          # Record com dados da tarefa
├── Events/
│   └── TarefaEventArgs.cs     # Argumentos customizados para eventos
├── Services/
│   ├── IRepositorio.cs        # Interface genérica <T>
│   ├── JsonRepositorio.cs     # Implementação com persistência JSON
│   ├── TarefaService.cs       # Lógica de negócio com eventos
│   └── RelatorioService.cs    # Serviço de relatórios
├── Extensions/
│   ├── EnumerableExtensions.cs  # Métodos para IEnumerable
│   └── TarefaExtensions.cs      # Métodos para TarefaItem
├── Program.cs                 # Menu interativo principal
├── TaskManagerAsync.csproj    # Projeto .NET 8.0
├── README.md                  # Documentação
├── .gitignore                 # Gitignore padrão
└── RESUMO_PROJETO.md          # Este arquivo
```

---

## Conceitos Avançados Demonstrados

### 1. **Delegates e Events** 
- `TarefaEventArgs` customizado
- 4 eventos: TarefaCriada, TarefaConcluida, TarefaCancelada, TarefaAtrasada
- Subscription e handlers de eventos

### 2. **Generics**
- Interface `IRepositorio<T>` com constraint `where T : class`
- Implementação genérica `JsonRepositorio<TarefaItem>`
- Métodos genéricos com predicados `Func<T, bool>`

### 3. **LINQ (Integrado em todo projeto)**
- GroupBy: agrupamento por status, prioridade, tags
- OrderBy/OrderByDescending: ordenação
- Where: filtragem
- Select/SelectMany: projeção e expansão
- FirstOrDefault, Count, Distinct, Sum, Average

### 4. **Async/Await**
- Todos os métodos de repositório são async
- Task<T> e Task para operações assíncronas
- Simulação de operações I/O com Task.Delay

### 5. **CancellationToken**
- Suporte em toda interface IRepositorio<T>
- CancellationTokenSource no Program.cs
- Operações respeitam cancelamento

### 6. **Pattern Matching**
- Switch expressions para status: ⏱️, 🔄, ✅, ❌
- Switch expressions para prioridade
- Pattern matching com guards: `var t when t.EstaAtrasada`

### 7. **Records**
- TarefaItem como record imutável
- Expressões `with` para criar novas instâncias
- Propriedades computadas (EstaAtrasada)

### 8. **Extension Methods**
- TabelaFormatada() para listar tarefas
- StatusEmoji(), PrioridadeTexto()
- CorStatus(), DescricaoCompleta()
- Múltiplas extensões de utilidade

### 9. **Sincronização de Threads**
- SemaphoreSlim(1, 1) para thread-safety
- WaitAsync e Release para acesso exclusivo
- Proteção de arquivo compartilhado

---

## Funcionalidades Principais

### Menu Interativo
1. **Listar Tarefas** - Exibe todas com formatação em tabela
2. **Criar Tarefa** - Cria com título, descrição, prioridade, data limite e tags
3. **Buscar Tarefas** - Filtro por status, prioridade, tag, título, atrasadas
4. **Marcar Concluída** - Muda status e dispara evento
5. **Cancelar Tarefa** - Cancela e dispara evento
6. **Visualizar Relatórios** - 5 tipos de relatório com LINQ
7. **Sair** - Encerra a aplicação

### Relatórios
- **Por Status**: Contagem e listagem por Pendente, EmAndamento, Concluida, Cancelada
- **Por Prioridade**: Distribuição de tarefas por nível de prioridade
- **Por Tag**: Agrupamento de tarefas por tag com taxa de conclusão
- **Métricas Gerais**: Total, concluídas, atrasadas, tempo médio
- **Vencimento**: Tarefas vencidas, próximas a vencer, sem data limite

### Persistência
- Arquivo JSON (`tarefas.json`) criado automaticamente
- Thread-safe com SemaphoreSlim
- Suporte completo a CRUD assíncrono

---

## Linguagem

**Todos os nomes de variáveis, comentários, strings de saída em Português Brasileiro**

- Nomes: `titulo`, `descricao`, `tarefaService`, `relatorioService`
- Comentários: XML documentation com explicações detalhadas
- Output: "Listar tarefas", "Criar nova tarefa", "Taxa de conclusão"

---

## Compilação e Execução

### Pré-requisitos
- .NET 8.0 SDK

### Compilar
```bash
cd /sessions/loving-exciting-pascal/mnt/ProjetosCursosDestinodev/projetos-git/gratuitos/csharp-intermediario-linq-generics-async-await
dotnet build
```

### Executar
```bash
dotnet run
```

### Limpar
```bash
dotnet clean
```

---

## Arquivos Criados

Total de 14 arquivos criados:

**Código:**
- 8 arquivos .cs (Models, Services, Extensions, Events, Program)

**Configuração:**
- 1 arquivo .csproj
- 1 arquivo .gitignore

**Documentação:**
- 1 arquivo README.md
- 2 arquivos de resumo (este arquivo + ESTRUTURA.txt)

---

## Qualidade do Código

✓ **XML Documentation**: Todos os tipos públicos e métodos documentados
✓ **Padrão de Nomenclatura**: PascalCase para classes/métodos, camelCase para variáveis
✓ **Null Safety**: Nullable reference types habilitados (#nullable enable)
✓ **Async Pattern**: Todos os métodos I/O são async
✓ **Exception Handling**: Try-catch adequado no Program.cs
✓ **LINQ Extensivo**: Uso de LINQ em todo projeto para transformações de dados
✓ **Orientado a Objetos**: Herança, interfaces, composição bem aplicadas
✓ **Functional Programming**: Extension methods, LINQ, delegates

---

## Casos de Uso Reais

O projeto demonstra padrões reais usados em aplicações profissionais:

- **Persistência**: JsonRepositorio simula um banco de dados real
- **Notificações**: Sistema de eventos para comunicação entre componentes
- **Relatórios**: Transformação e agregação de dados com LINQ
- **Interface**: Menu interativo simula uma aplicação real
- **Concorrência**: SemaphoreSlim previne race conditions

---

## Extensibilidade

O projeto está preparado para fácil extensão:

1. **Trocar Persistência**: Implementar `IRepositorio<T>` com SQL Server, MongoDB, etc
2. **Adicionar Tipos**: Criar novos tipos genéricos implementando a interface
3. **Novos Relatórios**: Adicionar métodos em RelatorioService
4. **Validação**: Adicionar FluentValidation
5. **Logging**: Integrar Serilog ou similar
6. **API Web**: Expor com ASP.NET Core

---

## Observações Importantes

- O arquivo `tarefas.json` é criado automaticamente na primeira execução
- A aplicação não requer banco de dados externo
- Totalmente offline - nenhuma dependência de rede
- Código compila sem warnings (exceto possivelmente do .NET SDK)
- Pronto para uso como material de aula ou referência

---

**Criado em**: 2026-03-28
**Versão**: 1.0
**Target**: .NET 8.0
