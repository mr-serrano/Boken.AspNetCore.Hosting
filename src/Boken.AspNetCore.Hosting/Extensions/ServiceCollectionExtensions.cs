using Boken.AspNetCore.Hosting.Configuration;
using Boken.AspNetCore.Hosting.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Boken.AspNetCore.Hosting.Extensions;

/// <summary>
/// Provides extension methods for registering Boken hosting services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers Boken hosting services and binds <see cref="BokenHostingOptions" /> from configuration.
    /// </summary>
    public static IServiceCollection AddBokenHosting(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<BokenHostingOptions>(
            configuration.GetSection(BokenHostingOptions.SectionName));

        services.AddHttpContextAccessor();

        services.AddSingleton<IAppUrlService, AppUrlService>();

        return services;
    }
}