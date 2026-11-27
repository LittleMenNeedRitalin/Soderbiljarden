using Soderbiljarden.Client.Models;

namespace Soderbiljarden.Client.Services;

/// <summary>Öppettider och prisregler. En enda källa till sanning för hela sajten.</summary>
public static class Venue
{
    public record Hours(TimeOnly Open, TimeOnly Close, bool ClosesNextDay);

    public static Hours? For(DayOfWeek d) => d switch
    {
        DayOfWeek.Monday => new(new(16, 0), new(23, 0), false),
        DayOfWeek.Tuesday or DayOfWeek.Wednesday or DayOfWeek.Thursday => new(new(16, 0), new(0, 0), true),
        DayOfWeek.Friday or DayOfWeek.Saturday => new(new(16, 0), new(1, 0), true),
        _ => null,
    };

    public static string Label(DayOfWeek d) => For(d) is { } h ? $"{h.Open:HH\\:mm} – {h.Close:HH\\:mm}" : "Stängt";

    static DateTime Now()
    {
        try { return TimeZoneInfo.ConvertTime(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("Europe/Stockholm")); }
        catch { return DateTime.Now; }
    }

    public static DateTime Today => Now().Date;

    public static (bool Open, string Text) Status()
    {
        var now = Now();
        // Efter midnatt gäller gårdagens öppettider.
        var yesterday = For(now.AddDays(-1).DayOfWeek);
        if (yesterday is { ClosesNextDay: true } y && TimeOnly.FromDateTime(now) < y.Close)
            return (true, $"Öppet nu · till {y.Close:HH\\:mm}");

        if (For(now.DayOfWeek) is { } h)
        {
            var t = TimeOnly.FromDateTime(now);
            if (t < h.Open) return (false, $"Stängt · öppnar {h.Open:HH\\:mm}");
            if (t >= h.Open && (h.ClosesNextDay || t < h.Close)) return (true, $"Öppet nu · till {h.Close:HH\\:mm}");
        }
        return (false, "Stängt just nu");
    }

    public static bool IsWeekend(DateTime d) => d.DayOfWeek is DayOfWeek.Friday or DayOfWeek.Saturday;

    public static IEnumerable<string> TimeSlots(DateTime d)
    {
        if (For(d.DayOfWeek) is not { } h) yield break;
        var last = h.ClosesNextDay ? 23 : h.Close.Hour - 1;
        for (var hr = h.Open.Hour; hr <= last; hr++) yield return $"{hr:00}:00";
    }

    // Priser
    public const int BiljardMonThu = 280, VipPerHour = 600, VipMinHours = 3, DartPerHour = 200, ShufflePerHour = 250;

    /// <summary>Returnerar (summa, fel). Fel är null om bokningen är tillåten.</summary>
    public static (int Total, string? Error) Quote(BookingRequest b)
    {
        if (b.Datum is not { } d) return (0, null);
        if (d.DayOfWeek == DayOfWeek.Sunday) return (0, "Vi har stängt på söndagar.");
        if (d.Date < Today) return (0, "Datumet har redan passerat.");

        var vip = b.VipRum;
        var tables = vip ? 0 : b.Biljardbord;
        if (IsWeekend(d))
        {
            if (b.Dartbanor > 0 || b.Shuffleboards > 0) return (0, "Dart och shuffleboard kan inte förbokas fredag–lördag (endast drop-in).");
            if (tables > 0) return (0, "Fredag–lördag kan endast VIP-rummet bokas.");
            if (vip && b.Timmar < VipMinHours) return (0, $"VIP-rummet har minst {VipMinHours} timmars bokning.");
        }
        var total = tables * BiljardMonThu * b.Timmar
                  + (vip ? VipPerHour * b.Timmar : 0)
                  + b.Dartbanor * DartPerHour * b.Timmar
                  + b.Shuffleboards * ShufflePerHour * b.Timmar;
        return (total, null);
    }
}
