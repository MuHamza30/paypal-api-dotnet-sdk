using System.Net.Http;

namespace SwaggerPetstore.Core.Request;

internal interface IRequest
{
    HttpContent Get();

    bool CanRetry { get; }
}