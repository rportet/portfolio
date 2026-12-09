namespace Portfolio.Models;

public sealed record ProfileLinks(string GitHub, string LinkedIn, string Email, string Cv)
{
    public string EmailHref => $"mailto:{Email}";
}
