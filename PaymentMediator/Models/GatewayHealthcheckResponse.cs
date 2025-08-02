namespace PaymentMediator.Models
{
    public class GatewayHealthcheckResponse
    {
        public bool Failing { get; set; }
        public int MinResponseTime { get; set; }
    }
}