using LearningPlatform.Core;
using LearningPlatform.Web.Components;
using LearningPlatform.Web.Services;
using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
string dataPath = builder.Configuration["Learning:DataPath"] ?? Path.Combine(builder.Environment.ContentRootPath, "App_Data", "platform.json");
builder.Services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(Path.GetDirectoryName(Path.GetFullPath(dataPath))!, "keys")));
builder.Services.AddSingleton<ILearningService>(new JsonLearningService(dataPath));
builder.Services.AddScoped<LearnerSession>();
var app = builder.Build();
if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/error", createScopeForErrors: true);
app.UseStaticFiles();
app.UseAntiforgery();
app.MapGet("/health", () => Results.Ok(new { status = "ok", application = "Курсор" }));
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
