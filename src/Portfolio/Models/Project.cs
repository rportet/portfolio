using System.Diagnostics.CodeAnalysis;

namespace Portfolio.Models;

public sealed record Project(
    string Slug,
    LocalizedText Title,
    LocalizedText Tagline,
    IReadOnlyList<string> Tags,
    string? Image,
    LocalizedText? ImageAlt,
    string? RepositoryUrl,
    string? DemoUrl,
    LocalizedText Context,
    IReadOnlyList<ProjectHighlight> Highlights)
{
    [MemberNotNullWhen(true, nameof(Image), nameof(ImageAlt))]
    public bool HasImage => !string.IsNullOrWhiteSpace(Image) && !string.IsNullOrWhiteSpace(ImageAlt?.Value);
}
