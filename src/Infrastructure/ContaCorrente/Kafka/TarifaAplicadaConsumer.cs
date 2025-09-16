using BankMore.ContaCorrente.Domain.Interfaces;
using BankMore.Tarifas.Domain.Events;
using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace BankMore.ContaCorrente.Infrastructure.Kafka;

public class TarifaAplicadaConsumer
{
    private readonly IMovimentoRepository movimentoRepository;
    private readonly ILogger<TarifaAplicadaConsumer> logger;

    public TarifaAplicadaConsumer(
        IMovimentoRepository movimentoRepository,
        ILogger<TarifaAplicadaConsumer> logger)
    {
        this.movimentoRepository = movimentoRepository;
        this.logger = logger;
    }

    public async Task ConsumeAsync(ConsumeResult<string, string> result)
    {
        try
        {
            var message = JsonSerializer.Deserialize<TarifaAplicadaEvent>(result.Message.Value);
            if (message == null) return;

            logger.LogInformation("Processando tarifa aplicada: {IdContaCorrente} - {Valor}", 
                message.IdContaCorrente, message.ValorTarifado);

            // Criar movimento de débito para a tarifa
            var movimento = Domain.Entities.Movimento.CriarDebito(
                Guid.NewGuid().ToString(),
                message.IdContaCorrente,
                message.ValorTarifado
            );

            await movimentoRepository.SalvarAsync(movimento);

            logger.LogInformation("Tarifa debitada com sucesso: {IdContaCorrente} - {Valor}", 
                message.IdContaCorrente, message.ValorTarifado);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao processar tarifa aplicada: {Message}", result.Message.Value);
            throw;
        }
    }
}
