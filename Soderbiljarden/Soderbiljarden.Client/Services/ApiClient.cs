using System.Net.Http.Json;
using Soderbiljarden.Client.Models;

namespace Soderbiljarden.Client.Services;

public class ApiClient(HttpClient http)
{
    public Task<bool> SendBookingAsync(BookingRequest r) => PostAsync("api/booking", r);
    public Task<bool> SendContactAsync(ContactRequest r) => PostAsync("api/contact", r);

    async Task<bool> PostAsync<T>(string url, T body)
    {
        try { return (await http.PostAsJsonAsync(url, body)).IsSuccessStatusCode; }
        catch (HttpRequestException) { return false; }
    }
}
