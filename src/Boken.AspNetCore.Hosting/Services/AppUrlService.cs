using Boken.AspNetCore.Hosting.Configuration;
using Boken.AspNetCore.Hosting.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Boken.AspNetCore.Hosting.Services;

/// <summary>
/// Default implementation of <see cref="IAppUrlService" />.
/// </summary>
public sealed class AppUrlService : IAppUrlService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly BokenHostingOptions _options;

    /// <summary>
    /// Initializes a new instance of the <see cref="AppUrlService" /> class.
    /// </summary>
    public AppUrlService(
        IHttpContextAccessor httpContextAccessor,
        IOptions<BokenHostingOptions> options)
    {
        _httpContextAccessor = httpContextAccessor;
        _options = options.Value;
    }

    /// <inheritdoc />
    public string GetPathBase()
    {
        return PathBaseNormalizer.Normalize(_options.PathBase);
    }

    /// <inheritdoc />
    public string GetPublicBaseUrl()
    {
        var configuredBaseUrl = _options.PublicBaseUrl?.TrimEnd('/');

        if (!string.IsNullOrWhiteSpace(configuredBaseUrl))
        {
            return configuredBaseUrl;
        }

        var request = _httpContextAccessor.HttpContext?.Request;

        if (request is null)
        {
            return string.Empty;
        }

        return $"{request.Scheme}://{request.Host}{request.PathBase}".TrimEnd('/');
    }

    /// <inheritdoc />
    public string ToAbsoluteUrl(string relativePath)
    {
        relativePath ??= string.Empty;

        var publicBaseUrl = GetPublicBaseUrl();

        if (string.IsNullOrWhiteSpace(publicBaseUrl))
        {
            return relativePath;
        }

        if (!relativePath.StartsWith('/'))
        {
            relativePath = "/" + relativePath;
        }

        return publicBaseUrl + relativePath;
    }
}