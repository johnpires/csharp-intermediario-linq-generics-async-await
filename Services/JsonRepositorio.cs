namespace TaskManagerAsync.Services;

using System.Text.Json;
using System.Text.Json.Serialization;
using TaskManagerAsync.Models;

/// <summary>
/// Implementação de repositório genérico usando persistência em JSON.
/// Demonstra:
/// - Implementação de interface genérica (IRepositorio<T>)
/// - Uso de SemaphoreSlim para thread-safety
/// - Serialização/desserialização com System.Text.Json
/// - Operações assíncronas com async/await
/// - CancellationToken para operações canceláveis
/// </summary>
/// <typeparam name="T">O tipo de entidade persistido em JSON</typeparam>
public class JsonRepositorio<T> : IRepositorio<T> where T : class
{
    private readonly string _caminhoDados;
    private readonly SemaphoreSlim _semaforo;
    private readonly JsonSerializerOptions _opcoes;

    public JsonRepositorio(string caminhoArquivo = "tarefas.json")
    {
        _caminhoDados = caminhoArquivo;

        // SemaphoreSlim com count=1 funciona como mutex para sincronização thread-safe
        _semaforo = new SemaphoreSlim(1, 1);

        // Configurar opções de serialização JSON
        _opcoes = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Converters =
            {
                new JsonStringEnumConverter(),
                new JsonConverterGuid()
            }
        };

        // Criar arquivo se não existir
        if (!File.Exists(_caminhoDados))
        {
            File.WriteAllText(_caminhoDados, "[]");
        }
    }

    /// <summary>
    /// Obtém todas as entidades de forma thread-safe e assíncrona.
    /// </summary>
    public async Task<List<T>> ObterTodosAsync(CancellationToken cancellationToken = default)
    {
        // Aguardar por permissão para acessar o arquivo
        await _semaforo.WaitAsync(cancellationToken);
        try
        {
            // Simular operação assíncrona com delay pequeno
            await Task.Delay(50, cancellationToken);

            var conteudo = await File.ReadAllTextAsync(_caminhoDados, cancellationToken);
            var dados = JsonSerializer.Deserialize<List<T>>(conteudo, _opcoes) ?? [];

            return dados;
        }
        finally
        {
            // Sempre liberar o semáforo
            _semaforo.Release();
        }
    }

    /// <summary>
    /// Obtém uma entidade pelo ID de forma assíncrona.
    /// </summary>
    public async Task<T?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var todas = await ObterTodosAsync(cancellationToken);

        // Usar reflexão para encontrar a propriedade Id
        var propriedadeId = typeof(T).GetProperty("Id");
        if (propriedadeId == null)
            return null;

        return todas.FirstOrDefault(x =>
        {
            var valor = propriedadeId.GetValue(x);
            return valor is Guid guid && guid == id;
        });
    }

    /// <summary>
    /// Busca entidades usando um predicado customizado.
    /// Demonstra o uso de Func<T, bool> (delegate) para filtros.
    /// </summary>
    public async Task<List<T>> BuscarAsync(Func<T, bool> predicado, CancellationToken cancellationToken = default)
    {
        var todas = await ObterTodosAsync(cancellationToken);
        // Usar LINQ Where com o predicado fornecido
        return todas.Where(predicado).ToList();
    }

    /// <summary>
    /// Adiciona uma nova entidade de forma assíncrona e thread-safe.
    /// </summary>
    public async Task<T> AdicionarAsync(T entidade, CancellationToken cancellationToken = default)
    {
        await _semaforo.WaitAsync(cancellationToken);
        try
        {
            await Task.Delay(50, cancellationToken);

            var todas = await ObterTodosAsync(cancellationToken);
            todas.Add(entidade);

            var json = JsonSerializer.Serialize(todas, _opcoes);
            await File.WriteAllTextAsync(_caminhoDados, json, cancellationToken);

            return entidade;
        }
        finally
        {
            _semaforo.Release();
        }
    }

    /// <summary>
    /// Atualiza uma entidade existente de forma assíncrona e thread-safe.
    /// </summary>
    public async Task<T> AtualizarAsync(T entidade, CancellationToken cancellationToken = default)
    {
        await _semaforo.WaitAsync(cancellationToken);
        try
        {
            await Task.Delay(50, cancellationToken);

            var todas = await ObterTodosAsync(cancellationToken);
            var propriedadeId = typeof(T).GetProperty("Id");

            if (propriedadeId == null)
                throw new InvalidOperationException($"Tipo {typeof(T).Name} não possui propriedade Id");

            var idDaEntidade = propriedadeId.GetValue(entidade);
            var indice = todas.FindIndex(x =>
            {
                var valor = propriedadeId.GetValue(x);
                return valor?.Equals(idDaEntidade) ?? false;
            });

            if (indice == -1)
                throw new InvalidOperationException($"Entidade com Id {idDaEntidade} não encontrada");

            todas[indice] = entidade;

            var json = JsonSerializer.Serialize(todas, _opcoes);
            await File.WriteAllTextAsync(_caminhoDados, json, cancellationToken);

            return entidade;
        }
        finally
        {
            _semaforo.Release();
        }
    }

    /// <summary>
    /// Remove uma entidade pelo ID de forma assíncrona e thread-safe.
    /// </summary>
    public async Task<bool> RemoverAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _semaforo.WaitAsync(cancellationToken);
        try
        {
            await Task.Delay(50, cancellationToken);

            var todas = await ObterTodosAsync(cancellationToken);
            var propriedadeId = typeof(T).GetProperty("Id");

            if (propriedadeId == null)
                return false;

            var indice = todas.FindIndex(x =>
            {
                var valor = propriedadeId.GetValue(x);
                return valor is Guid guid && guid == id;
            });

            if (indice == -1)
                return false;

            todas.RemoveAt(indice);

            var json = JsonSerializer.Serialize(todas, _opcoes);
            await File.WriteAllTextAsync(_caminhoDados, json, cancellationToken);

            return true;
        }
        finally
        {
            _semaforo.Release();
        }
    }

    /// <summary>
    /// Conta o número total de entidades de forma assíncrona.
    /// </summary>
    public async Task<int> ContarAsync(CancellationToken cancellationToken = default)
    {
        var todas = await ObterTodosAsync(cancellationToken);
        return todas.Count;
    }

    /// <summary>
    /// Limpa todos os dados do repositório (útil para testes).
    /// </summary>
    public async Task LimparAsync(CancellationToken cancellationToken = default)
    {
        await _semaforo.WaitAsync(cancellationToken);
        try
        {
            await File.WriteAllTextAsync(_caminhoDados, "[]", cancellationToken);
        }
        finally
        {
            _semaforo.Release();
        }
    }
}

/// <summary>
/// Conversor customizado para serialização de Guid em JSON.
/// System.Text.Json por padrão serializa Guid com hífens, este mantém o formato padrão.
/// </summary>
internal class JsonConverterGuid : JsonConverter<Guid>
{
    public override Guid Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        return value == null ? Guid.Empty : Guid.Parse(value);
    }

    public override void Write(Utf8JsonWriter writer, Guid value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }
}
