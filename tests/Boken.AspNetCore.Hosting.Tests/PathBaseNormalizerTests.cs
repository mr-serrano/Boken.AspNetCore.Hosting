using Boken.AspNetCore.Hosting.Utilities;

namespace Boken.AspNetCore.Hosting.Tests;

public sealed class PathBaseNormalizerTests
{
    [Theory]
    [InlineData(null, "")]
    [InlineData("", "")]
    [InlineData(" ", "")]
    [InlineData("/", "")]
    [InlineData("app", "/app")]
    [InlineData("/app", "/app")]
    [InlineData("/app/", "/app")]
    [InlineData("app/", "/app")]
    [InlineData("/preview/pathviewer/", "/preview/pathviewer")]
    public void Normalize_ReturnsExpectedValue(string? input, string expected)
    {
        var result = PathBaseNormalizer.Normalize(input);

        Assert.Equal(expected, result);
    }
}