using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Soderbiljarden.Shared.Services;
using Soderbiljarden.Static;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Ingen server på GitHub Pages, så formulären körs i demoläge.
builder.Services.AddScoped(_ => new ApiClient(new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) }, demo: true));

await builder.Build().RunAsync();
