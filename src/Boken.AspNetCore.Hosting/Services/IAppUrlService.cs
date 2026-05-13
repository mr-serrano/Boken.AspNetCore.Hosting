namespace Boken.AspNetCore.Hosting.Services;

/// <summary>
/// Provides helpers for generating application-aware URLs.
/// </summary>
public interface IAppUrlService
{
    /// <summary>
    /// Gets the configured application PathBase.
    /// </summary>
    string GetPathBase();

    /// <summary>
    /// Gets the configured or request-derived public base URL.
    /// </summary>
    string GetPublicBaseUrl();

    /// <summary>
    /// Converts a relative path into an absolute public URL.
    /// </summary>
    string ToAbsoluteUrl(string relativePath);
}