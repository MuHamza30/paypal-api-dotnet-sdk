using Microsoft.Extensions.Logging;

namespace SwaggerPetstore.Core;

public sealed record RequestOptions
{
    public LogLevel? LogLevel { get; init; }
}
