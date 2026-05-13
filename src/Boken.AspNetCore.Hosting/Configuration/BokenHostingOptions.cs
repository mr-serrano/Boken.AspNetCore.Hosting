namespace Boken.AspNetCore.Hosting.Configuration;

/// <summary>
/// Options used to configure hosting-related behavior for an ASP.NET Core application.
/// </summary>
public sealed class BokenHostingOptions
{
    /// <summary>
    /// Default configuration section name.
    /// </summary>
    public const string SectionName = "BokenHosting";

    /// <summary>
    /// Optional application PathBase, for example "/my-app".
    /// </summary>
    public string? PathBase { get; set; }

    /// <summary>
    /// Optional public base URL used to generate absolute URLs.
    /// Example: "https://example.com/my-app".
    /// </summary>
    public string? PublicBaseUrl { get; set; }

    /// <summary>
    /// Enables forwarded headers support.
    /// </summary>
    public bool UseForwardedHeaders { get; set; } = true;

    /// <summary>
    /// Indicates whether lowercase URL options should be enabled by the consuming application.
    /// </summary>
    public bool ForceLowercaseUrls { get; set; } = true;
}