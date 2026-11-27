using System.Net.Http.Json;
using Soderbiljarden.Shared.Models;

namespace Soderbiljarden.Shared.Services;

/// <param name="demo">Demoläge (t.ex. GitHub Pages): inget skickas, formulären visar bara bekräftelsen.</param>
public class ApiClient(HttpClient http, bool demo = false)
{
    public bool Demo => demo;

    public Task<bool> SendBookingAsync(BookingRequest r) => PostAsync("api/booking", r);
    public Task<bool> SendContactAsync(ContactRequest r) => PostAsync("api/contact", r);

    async Task<bool> PostAsync<T>(string url, T body)
    {
        if (demo) { await Task.Delay(600); return true; }
        try { return (await http.PostAsJsonAsync(url, body)).IsSuccessStatusCode; }
        catch (HttpRequestException) { return false; }
    }
}
