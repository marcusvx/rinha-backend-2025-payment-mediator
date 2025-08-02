using System.Net;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using PaymentMediator.Models;
using PaymentMediator.Services;
using StackExchange.Redis;

namespace PaymentMediator.Tests
{
    public class PaymentGatewayAvailabilityServiceTests
    {
        private readonly Mock<IConnectionMultiplexer> _mockRedis;
        private readonly Mock<IDatabase> _mockDatabase;
        private readonly Mock<ILogger<PaymentGatewayAvailabilityService>> _mockLogger;

        public PaymentGatewayAvailabilityServiceTests()
        {
            _mockRedis = new Mock<IConnectionMultiplexer>();
            _mockDatabase = new Mock<IDatabase>();
            _mockLogger = new Mock<ILogger<PaymentGatewayAvailabilityService>>();
            
            _mockRedis.Setup(x => x.GetDatabase(It.IsAny<int>(), It.IsAny<object>()))
                .Returns(_mockDatabase.Object);
        }

        private static AppSettings GetAppSettings(string defaultUrl = "http://default/", string fallbackUrl = "http://fallback/")
        {
            return new AppSettings
            {
                DefaultPaymentProcessorUrl = defaultUrl,
                FallbackPaymentProcessorUrl = fallbackUrl
            };
        }

        private static HttpClient GetMockHttpClient(HttpStatusCode statusCode, string responseContent)
        {
            var handlerMock = new Mock<HttpMessageHandler>();
            handlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = statusCode,
                    Content = new StringContent(responseContent)
                });
            return new HttpClient(handlerMock.Object);
        }

        [Fact]
        public void GetAvailablePaymentGateway_ReturnsDefault_WhenNoLastAvailable()
        {
            var httpClient = GetMockHttpClient(HttpStatusCode.OK, "{\"Failing\":false}");
            var appSettings = GetAppSettings();
            var service = new PaymentGatewayAvailabilityService(
                httpClient, 
                appSettings,
                _mockRedis.Object,
                _mockLogger.Object);

            var result = service.GetAvailablePaymentGateway();

            Assert.Equal("http://default/", result);
        }

        [Fact]
        public async Task UpdateAvailability_SetsLastAvailable_WhenServiceHealthy()
        {
            var httpClient = GetMockHttpClient(HttpStatusCode.OK, "{\"Failing\":false}");
            var appSettings = GetAppSettings();
            _mockDatabase.Setup(x => x.KeyExists("available-payment-processor", CommandFlags.None))
                .Returns(false);

            var service = new PaymentGatewayAvailabilityService(
                httpClient, 
                appSettings,
                _mockRedis.Object,
                _mockLogger.Object);

            await service.UpdateAvailability();

            Assert.Equal("http://default/", service.GetAvailablePaymentGateway());
        }

        [Fact]
        public async Task UpdateAvailability_SwitchesToFallback_WhenServiceFailing()
        {
            var httpClient = GetMockHttpClient(HttpStatusCode.OK, "{\"Failing\":true}");
            var appSettings = GetAppSettings();
            _mockDatabase.Setup(x => x.KeyExists("available-payment-processor", CommandFlags.None))
                .Returns(false);

            var service = new PaymentGatewayAvailabilityService(
                httpClient, 
                appSettings,
                _mockRedis.Object,
                _mockLogger.Object);

            await service.UpdateAvailability();

            Assert.Equal("http://fallback/", service.GetAvailablePaymentGateway());
        }

        [Fact]
        public async Task UpdateAvailability_SwitchesToFallback_OnException()
        {
            var handlerMock = new Mock<HttpMessageHandler>();
            handlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ThrowsAsync(new HttpRequestException());
            var httpClient = new HttpClient(handlerMock.Object);
            var appSettings = GetAppSettings();
            _mockDatabase.Setup(x => x.KeyExists("available-payment-processor", CommandFlags.None))
                .Returns(false);

            var service = new PaymentGatewayAvailabilityService(
                httpClient, 
                appSettings,
                _mockRedis.Object,
                _mockLogger.Object);

            await service.UpdateAvailability();

            Assert.Equal("http://fallback/", service.GetAvailablePaymentGateway());
        }
    }
}