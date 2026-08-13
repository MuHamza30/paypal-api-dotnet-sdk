using SwaggerPetstore.Core.Configuration;
using SwaggerPetstore.Servers;

namespace SwaggerPetstore;

public class SwaggerPetstoreClientOptions
{
    public ServerEnvironment Environment { get; set; } = ServerEnvironment.Default();
    public RetryOptions Retry { get; set; } = RetryOptions.Default();
    public LoggingOptions Logging { get; set; } = new();
    public ServerOptions Server { get; set; } = new();
    public string? PetstoreAuth { get; set; }
    public string? ApiKey { get; set; }
}
