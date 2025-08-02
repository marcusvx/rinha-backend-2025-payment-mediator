using System.Text.Json;
using PaymentMediator.Models;
using StackExchange.Redis;

namespace PaymentMediator.Services
{
    public class PaymentGatewayAvailabilityService(
        HttpClient httpClient,
        AppSettings appSettings,
        IConnectionMultiplexer connectionMultiplexer,
        ILogger<PaymentGatewayAvailabilityService> logger)
        : IPaymentGatewayAvailabilityService, IHostedService, IDisposable
    {
        private readonly string _defaultProcessorUrl = appSettings.DefaultPaymentProcessorUrl ??
                                                       throw new ArgumentNullException(
                                                           "Default payment processor URL is not configured.");

        private readonly string _fallbackProcessorUrl = appSettings.FallbackPaymentProcessorUrl ??
                                                        throw new ArgumentNullException(
                                                            "Fallback payment processor URL is not configured.");

        private string? _lastAvailableProcessorUrl;
        private Timer? _timer = null;

        public string GetAvailablePaymentGateway()
        {
            return _lastAvailableProcessorUrl ?? _defaultProcessorUrl;
        }

        public async Task UpdateAvailability()
        {
            logger.LogInformation("Checking payment gateway availability.");

            var redisDb = connectionMultiplexer.GetDatabase();
            string currentAvailableUrl = _lastAvailableProcessorUrl ?? _defaultProcessorUrl;
            bool serviceIsFailing = false;

            try
            {
                var result = await httpClient.GetAsync($"{currentAvailableUrl}/service-health");
                result.EnsureSuccessStatusCode();

                string body = await result.Content.ReadAsStringAsync();
                var serviceHealthResponse = JsonSerializer.Deserialize<GatewayHealthcheckResponse>(body);

                serviceIsFailing = serviceHealthResponse?.Failing ?? true;
            }
            catch
            {
                logger.LogError(
                    "Failed to check payment gateway availability. Setting payment gateway to alternative.");
                serviceIsFailing = true;
            }

            var alternateProcessorUrl = currentAvailableUrl == _defaultProcessorUrl
                ? _fallbackProcessorUrl
                : _defaultProcessorUrl;

            _lastAvailableProcessorUrl = serviceIsFailing ? alternateProcessorUrl : currentAvailableUrl;
            redisDb.StringSet("available-payment-processor", _lastAvailableProcessorUrl, TimeSpan.FromMinutes(10));
            logger.LogInformation(
                "Payment gateway availability {serviceIsFailing} setting {_lastAvailableProcessorUrl} as current available.",
                serviceIsFailing, _lastAvailableProcessorUrl);
        }

        private void Heartbeat(object? state)
        {
            _ = UpdateAvailability();
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _timer = new Timer(Heartbeat, null, TimeSpan.Zero, TimeSpan.FromSeconds(5));
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _timer?.Dispose();
            httpClient.Dispose();
        }
    }
}