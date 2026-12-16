using LearningPlatform.Core;
using LearningPlatform.Web.Services;
using Microsoft.AspNetCore.Components;

namespace LearningPlatform.Web.Components.Shared;

public class PlatformPage : ComponentBase, IDisposable
{
    [Inject] protected ILearningService Store { get; set; } = null!;
    [Inject] protected LearnerSession Session { get; set; } = null!;
    [Inject] protected NavigationManager Nav { get; set; } = null!;
    protected PlatformData Data = new PlatformData();
    protected string Error = "";
    protected string Notice = "";
    private bool disposed;

    protected override void OnInitialized()
    {
        Reload(); Store.Changed += Refresh; Session.Changed += Refresh;
    }
    protected void Reload() { Data = Store.Read(); }
    private void Refresh()
    {
        if (disposed) return;
        _ = InvokeAsync(() => { if (!disposed) { Reload(); StateHasChanged(); } });
    }
    protected bool Run(Action action, string message = "")
    {
        Error = ""; Notice = "";
        try { action(); Reload(); Notice = message; return true; }
        catch (Exception ex) when (ex is InvalidOperationException || ex is System.ComponentModel.DataAnnotations.ValidationException || ex is IOException || ex is UnauthorizedAccessException)
        { Error = ex is IOException || ex is UnauthorizedAccessException ? "Не удалось сохранить данные. Проверьте доступ к папке App_Data." : ex.Message; return false; }
    }
    public void Dispose() { disposed = true; Store.Changed -= Refresh; Session.Changed -= Refresh; }
}
