using System.Diagnostics.CodeAnalysis;

namespace Portfolio;

public static class SupportedCultures
{
    public const string French = "fr";
    public const string English = "en";
    public const string Default = French;

    public static bool IsSupported([NotNullWhen(true)] string? culture) => culture is French or English;
}
