namespace Portfolio.Components;

public static class SiteSections
{
    public const string Formation = "formation";
    public const string Experiences = "experiences";
    public const string Projects = "projets";
    public const string Contact = "contact";

    public static IReadOnlyList<SiteSection> All { get; } =
    [
        new(Formation, "SiteHeader_NavFormation"),
        new(Experiences, "SiteHeader_NavExperiences"),
        new(Projects, "SiteHeader_NavProjects"),
        new(Contact, "SiteHeader_NavContact")
    ];
}
