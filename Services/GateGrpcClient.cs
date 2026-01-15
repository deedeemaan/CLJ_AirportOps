using CLJ_AirportOps.Grpc;
using Grpc.Net.Client;

namespace CLJ_AirportOps.Services
{
    public class GateGrpcClient
    {
        private readonly IConfiguration _config;

        public GateGrpcClient(IConfiguration config)
        {
            _config = config;
        }

        public async Task<GateReply> SuggestGateAsync(int terminalId, bool isInternational, DateTime scheduledTime)
        {
            var channel = GrpcChannel.ForAddress(
                _config["Grpc:GateServiceUrl"]!
            );

            var client = new GateSuggester.GateSuggesterClient(channel);

            var request = new GateRequest
            {
                TerminalId = terminalId,
                IsInternational = isInternational,
                ScheduledTime = scheduledTime.ToString("o")
            };

            return await client.SuggestGateAsync(request);
        }
    }
}
