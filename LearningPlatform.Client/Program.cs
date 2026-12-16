using LearningPlatform.Core;
using LearningPlatform.Web.Services;
using LearningPlatform.Client;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<Root>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddSingleton<ILearningService>(sp => new BrowserLearningService((IJSInProcessRuntime)sp.GetRequiredService<IJSRuntime>()));
builder.Services.AddScoped<LearnerSession>();
await builder.Build().RunAsync();
