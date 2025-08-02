namespace PaymentMediator.Services
{
    public interface IPaymentGatewayAvailabilityService
    {
        string GetAvailablePaymentGateway();

        Task UpdateAvailability();
    }
}