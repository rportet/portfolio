using System.Globalization;

namespace Portfolio.Models;

public sealed record LocalizedText(string Fr, string En)
{
    public string Value =>
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == SupportedCultures.English ? En : Fr;
}
