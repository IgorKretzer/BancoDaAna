using BankMore.ContaCorrente.Domain.Entities;
using BankMore.ContaCorrente.Domain.Interfaces;
using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Caching.Memory;
using ContaCorrenteEntity = BankMore.ContaCorrente.Domain.Entities.ContaCorrente;

namespace BankMore.ContaCorrente.Infrastructure.Data;

public class ContaCorrenteRepository : IContaCorrenteRepository
{
    private readonly string connectionString;
    private readonly IMemoryCache cache;

    public ContaCorrenteRepository(IConfiguration configuration, IMemoryCache cache)
    {
        connectionString = configuration.GetConnectionString("DefaultConnection")!;
        this.cache = cache;
    }

    public async Task<ContaCorrenteEntity?> ObterPorIdAsync(string id)
    {
        var cacheKey = $"conta_{id}";
        
        if (cache.TryGetValue(cacheKey, out ContaCorrenteEntity? cachedConta))
        {
            return cachedConta;
        }

        const string sql = @"
            SELECT IdContaCorrente, Numero, Nome, Cpf, Ativo, Senha, Salt 
            FROM contacorrente 
            WHERE IdContaCorrente = @Id";

        using var connection = new SqliteConnection(connectionString);
        var result = await connection.QueryFirstOrDefaultAsync<ContaCorrenteDto>(sql, new { Id = id });
        
        var conta = result?.ToEntity();
        if (conta != null)
        {
            cache.Set(cacheKey, conta, TimeSpan.FromMinutes(15));
        }
        
        return conta;
    }

    public async Task<ContaCorrenteEntity?> ObterPorNumeroAsync(int numero)
    {
        var cacheKey = $"conta_numero_{numero}";
        
        if (cache.TryGetValue(cacheKey, out ContaCorrenteEntity? cachedConta))
        {
            return cachedConta;
        }

        const string sql = @"
            SELECT IdContaCorrente, Numero, Nome, Cpf, Ativo, Senha, Salt 
            FROM contacorrente 
            WHERE Numero = @Numero";

        using var connection = new SqliteConnection(connectionString);
        var result = await connection.QueryFirstOrDefaultAsync<ContaCorrenteDto>(sql, new { Numero = numero });
        
        var conta = result?.ToEntity();
        if (conta != null)
        {
            cache.Set(cacheKey, conta, TimeSpan.FromMinutes(15));
        }
        
        return conta;
    }

    public async Task<ContaCorrenteEntity?> ObterPorCpfAsync(string cpf)
    {
        
        const string sql = @"
            SELECT IdContaCorrente, Numero, Nome, Cpf, Ativo, Senha, Salt 
            FROM contacorrente 
            WHERE Cpf = @Cpf";

        using var connection = new SqliteConnection(connectionString);
        var result = await connection.QueryFirstOrDefaultAsync<ContaCorrenteDto>(sql, new { Cpf = $"%{cpf}%" });
        
        return result?.ToEntity();
    }

    public async Task<int> ObterProximoNumeroContaAsync()
    {
        const string sql = "SELECT COALESCE(MAX(Numero), 0) + 1 FROM contacorrente";

        using var connection = new SqliteConnection(connectionString);
        return await connection.QuerySingleAsync<int>(sql);
    }

    public async Task SalvarAsync(ContaCorrenteEntity conta)
    {
        const string sql = @"
            INSERT INTO contacorrente (IdContaCorrente, Numero, Nome, Cpf, Ativo, Senha, Salt)
            VALUES (@IdContaCorrente, @Numero, @Nome, @Cpf, @Ativo, @Senha, @Salt)";

        using var connection = new SqliteConnection(connectionString);
        await connection.ExecuteAsync(sql, new
        {
            IdContaCorrente = conta.IdContaCorrente,
            Numero = conta.Numero,
            Nome = conta.Nome,
            Cpf = conta.Cpf,
            Ativo = conta.Ativo ? 1 : 0,
            Senha = conta.Senha,
            Salt = conta.Salt
        });
    }

    public async Task AtualizarAsync(ContaCorrenteEntity conta)
    {
        const string sql = @"
            UPDATE contacorrente 
            SET Ativo = @Ativo
            WHERE IdContaCorrente = @IdContaCorrente";

        using var connection = new SqliteConnection(connectionString);
        await connection.ExecuteAsync(sql, new
        {
            IdContaCorrente = conta.IdContaCorrente,
            Ativo = conta.Ativo ? 1 : 0
        });

        // Invalidar cache
        cache.Remove($"conta_{conta.IdContaCorrente}");
        cache.Remove($"conta_numero_{conta.Numero}");
    }
}

internal class ContaCorrenteDto
{
    public string IdContaCorrente { get; set; } = string.Empty;
    public int Numero { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public int Ativo { get; set; }
    public string Senha { get; set; } = string.Empty;
    public string Salt { get; set; } = string.Empty;

    public ContaCorrenteEntity ToEntity()
    {
        var conta = new ContaCorrenteEntity(IdContaCorrente, Numero, Nome, Cpf, Senha, Salt);
        if (Ativo == 0)
        {
            conta.Inativar();
        }
        return conta;
    }
}
