using Microsoft.Extensions.Configuration;

namespace PaymentMediator.Models
{
    public class AppSettings
    {
        [ConfigurationKeyName("REDIS_CONNECTION_STRING")]
        public string RedisConnectionString { get; set; } = "localhost:6379";

        [ConfigurationKeyName("DEFAULT_PAYMENT_PROCESSOR_URL")]
        public string DefaultPaymentProcessorUrl { get; set; } = "http://payment-processor-default:8080/payments";

        [ConfigurationKeyName("FALLBACK_PAYMENT_PROCESSOR_URL")]
        public string FallbackPaymentProcessorUrl { get; set; } = "http://payment-processor-fallback:8080/payments";
    }
}
