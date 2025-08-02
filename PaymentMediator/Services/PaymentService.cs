using PaymentMediator.Models;

namespace PaymentMediator.Services
{
    public class PaymentService(
        HttpClient httpClient,
        IPaymentGatewayAvailabilityService availabilityService) : IPaymentService
    {
        private readonly HttpClient _httpClient = httpClient;

        public async Task ProcessAsync(PaymentRequest request)
        {
            var payload = new { request.CorrelationId, request.Amount, RequestedAt = DateTime.UtcNow };

            try
            {
                var processorUrl = availabilityService.GetAvailablePaymentGateway();
                var response = await _httpClient.PostAsJsonAsync(processorUrl, payload);
                response.EnsureSuccessStatusCode();
            }
            catch
            {
                
            }
        }

        public Task<PaymentSummary> GetSummary(DateTime? from, DateTime? to)
        {
            // TODO: Implementar a lógica de armazenamento para obter o resumo real
            var summary = new PaymentSummary
            {
                Default = new SummaryDetails { TotalAmount = 0, TotalRequests = 0 },
                Fallback = new SummaryDetails { TotalAmount = 0, TotalRequests = 0 }
            };
            return Task.FromResult(summary);
        }
    }
}
