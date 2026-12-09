using System.Globalization;

namespace Portfolio.Components;

public static class DateFormatting
{
    public static string MachineDate(DateOnly date) => date.ToString("yyyy-MM", CultureInfo.InvariantCulture);
}
