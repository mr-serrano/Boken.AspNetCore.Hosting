namespace Boken.AspNetCore.Hosting.Utilities;

/// <summary>
/// Provides normalization helpers for ASP.NET Core PathBase values.
/// </summary>
public static class PathBaseNormalizer
{
    /// <summary>
    /// Normalizes a PathBase value by trimming whitespace, ensuring a leading slash,
    /// and removing trailing slashes.
    /// </summary>
    public static string Normalize(string? pathBase)
    {
        if (string.IsNullOrWhiteSpace(pathBase))
        {
            return string.Empty;
        }

        var normalized = pathBase.Trim();

        if (normalized == "/")
        {
            return string.Empty;
        }

        if (!normalized.StartsWith('/'))
        {
            normalized = "/" + normalized;
        }

        normalized = normalized.TrimEnd('/');

        return normalized;
    }
}