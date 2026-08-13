using SwaggerPetstore.Core.Authentication;
using SwaggerPetstore.Core.Authentication.ApiKey;

namespace SwaggerPetstore;

internal sealed class AuthSchemes
{
    public IAuthScheme PetstoreAuth { get; }
    public IAuthScheme ApiKey { get; }

    public AuthSchemes(SwaggerPetstoreClientOptions options)
    {
        PetstoreAuth = ApiKeyHeaderScheme.Create("Authorization", options.PetstoreAuth);
        ApiKey = ApiKeyHeaderScheme.Create("api_key", options.ApiKey);
    }
}
