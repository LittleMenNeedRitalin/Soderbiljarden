using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.HttpOverrides;
using Soderbiljarden.Client.Models;
using Soderbiljarden.Client.Services;
using Soderbiljarden.Components;
using Soderbiljarden.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();

// ApiClient behövs även på servern, eftersom interaktiva komponenter förrenderas där.
builder.Services.AddScoped(sp => new ApiClient(new HttpClient { BaseAddress = new Uri(sp.GetRequiredService<NavigationManager>().BaseUri) }));
builder.Services.AddSingleton<Mailer>();
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = 429;
    o.AddPolicy("forms", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "x",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(10) }));
});

// Bakom Azures proxy: använd riktig klient-IP (rate limiting) och https-schema.
builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    o.KnownIPNetworks.Clear();
    o.KnownProxies.Clear();
});

var app = builder.Build();
app.UseForwardedHeaders();

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseRateLimiter();
app.UseAntiforgery();

app.MapStaticAssets();

// ───────── Formulär-API ─────────
app.MapPost("/api/booking", async (BookingRequest b, Mailer mail) =>
{
    if (!Validate(b, out var errors)) return Results.ValidationProblem(errors);
    var (total, error) = Venue.Quote(b);
    if (error is not null) return Results.ValidationProblem(new Dictionary<string, string[]> { ["booking"] = [error] });
    if (b.Biljardbord + b.Dartbanor + b.Shuffleboards == 0 && !b.VipRum)
        return Results.ValidationProblem(new Dictionary<string, string[]> { ["booking"] = ["Välj minst en aktivitet."] });

    var sb = new StringBuilder()
        .AppendLine($"Ny bokningsförfrågan ({b.Activity})").AppendLine()
        .AppendLine($"Datum: {b.Datum:yyyy-MM-dd}  Tid: {b.Tid}  Timmar: {b.Timmar}")
        .AppendLine($"Biljardbord: {(b.VipRum ? "VIP-rummet" : b.Biljardbord.ToString())}")
        .AppendLine($"Dartbanor: {b.Dartbanor}")
        .AppendLine($"Shuffleboards: {b.Shuffleboards}")
        .AppendLine($"Uppskattat pris: {total} kr").AppendLine()
        .AppendLine($"Namn: {b.Namn}").AppendLine($"Email: {b.Email}").AppendLine($"Telefon: {b.Telefon}")
        .AppendLine($"Önskemål: {b.Onskemal}");
    await mail.SendAsync($"Bokningsförfrågan {b.Datum:yyyy-MM-dd} {b.Tid}", sb.ToString(), b.Email);
    return Results.Ok();
}).RequireRateLimiting("forms").DisableAntiforgery();

app.MapPost("/api/contact", async (ContactRequest c, Mailer mail) =>
{
    if (!Validate(c, out var errors)) return Results.ValidationProblem(errors);
    await mail.SendAsync("Meddelande från webbplatsen",
        $"Namn: {c.Namn}\nEmail: {c.Email}\nTelefon: {c.Telefon}\n\n{c.Meddelande}", c.Email);
    return Results.Ok();
}).RequireRateLimiting("forms").DisableAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(Soderbiljarden.Client._Imports).Assembly);

app.Run();

static bool Validate(object m, out Dictionary<string, string[]> errors)
{
    var results = new List<ValidationResult>();
    var ok = Validator.TryValidateObject(m, new ValidationContext(m), results, validateAllProperties: true);
    errors = results.GroupBy(r => r.MemberNames.FirstOrDefault() ?? "")
                    .ToDictionary(g => g.Key, g => g.Select(r => r.ErrorMessage ?? "Ogiltigt").ToArray());
    return ok;
}
