using Boken.AspNetCore.Hosting.Configuration;
using Boken.AspNetCore.Hosting.Utilities;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Boken.AspNetCore.Hosting.Extensions;

/// <summary>
/// Provides extension methods for configuring Boken hosting middleware.
/// </summary>
public static class ApplicationBuilderExtensions
{
    /// <summary>
    /// Applies Boken hosting middleware, including forwarded headers and PathBase configuration.
    /// </summary>
    public static IApplicationBuilder UseBokenHosting(
        this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();

        var options =
            scope.ServiceProvider
                .GetRequiredService<IOptions<BokenHostingOptions>>()
                .Value;

        if (options.UseForwardedHeaders)
        {
            var forwardedHeadersOptions = new ForwardedHeadersOptions
            {
                ForwardedHeaders =
                    ForwardedHeaders.XForwardedFor |
                    ForwardedHeaders.XForwardedProto
            };

            app.UseForwardedHeaders(forwardedHeadersOptions);
        }

        var normalizedPathBase =
            PathBaseNormalizer.Normalize(options.PathBase);

        if (!string.IsNullOrWhiteSpace(normalizedPathBase))
        {
            app.UsePathBase(normalizedPathBase);
        }

        return app;
    }
}