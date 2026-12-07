using Confluent.Kafka;
using Microsoft.Extensions.Configuration;

namespace _15_Calculator.Services
{
    public class KafkaProducerHandler : IDisposable
    {
        private readonly IProducer<byte[], byte[]> _kafkaProducer;

        public KafkaProducerHandler(IConfiguration config)
        {
            var producerConfig = new ProducerConfig
            {
                BootstrapServers = config["Kafka:ProducerSettings:BootstrapServers"],
                SaslMechanism = SaslMechanism.Plain,
                SecurityProtocol = SecurityProtocol.Plaintext
            };

            _kafkaProducer = new ProducerBuilder<byte[], byte[]>(producerConfig).Build();
        }

        public Task<DeliveryResult<byte[], byte[]>> ProduceAsync(
            string topic,
            Message<byte[], byte[]> message)
            => _kafkaProducer.ProduceAsync(topic, message);

        public void Flush(TimeSpan timeout)
            => _kafkaProducer.Flush(timeout);

        public void Dispose()
        {
            _kafkaProducer.Dispose();
        }
    }
}
