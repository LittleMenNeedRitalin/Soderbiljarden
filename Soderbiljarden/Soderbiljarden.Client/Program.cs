using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Soderbiljarden.Shared.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// API:t körs på samma server som sajten, så vi anropar samma adress.
builder.Services.AddScoped(_ => new ApiClient(new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) }));

await builder.Build().RunAsync();
