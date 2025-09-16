using BankMore.Transferencia.Domain.Interfaces;
using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace BankMore.Transferencia.Infrastructure.Services;

public class MessageProducer : IMessageProducer
{
    private readonly IProducer<string, string> producer;
    private readonly ILogger<MessageProducer> logger;

    public MessageProducer(ILogger<MessageProducer> logger)
    {
        var config = new ProducerConfig
        {
            BootstrapServers = "localhost:9092"
        };

        this.producer = new ProducerBuilder<string, string>(config).Build();
        this.logger = logger;
    }

    public async Task ProduceAsync<T>(string topic, T message)
    {
        try
        {
            var messageJson = JsonSerializer.Serialize(message);
            var kafkaMessage = new Message<string, string>
            {
                Key = Guid.NewGuid().ToString(),
                Value = messageJson
            };

            await producer.ProduceAsync(topic, kafkaMessage);
            logger.LogInformation("Mensagem enviada para o tópico {Topic}: {Message}", topic, messageJson);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao enviar mensagem para o tópico {Topic}", topic);
            throw;
        }
    }

    public void Dispose()
    {
        producer?.Dispose();
    }
}
