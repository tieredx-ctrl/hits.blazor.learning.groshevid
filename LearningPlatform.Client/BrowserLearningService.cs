using System.Text.Json;
using LearningPlatform.Core;
using Microsoft.JSInterop;

namespace LearningPlatform.Client;

public class BrowserLearningService : LearningServiceBase
{
    public override bool UsesBrowserStorage { get { return true; } }
    private readonly IJSInProcessRuntime js;
    private readonly DotNetObjectReference<BrowserLearningService> reference;
    public string StorageError { get; private set; } = "";

    public BrowserLearningService(IJSInProcessRuntime js)
    {
        this.js = js;
        data = SeedData.Create();
        reference = DotNetObjectReference.Create(this);
        try
        {
            string? json = js.Invoke<string?>("cursorStorage.read");
            if (json == null) Persist(data);
            else data = Parse(json);
            js.InvokeVoid("cursorStorage.listen", reference);
        }
        catch (Exception ex) when (ex is JSException || ex is JsonException || ex is InvalidDataException || ex is InvalidOperationException)
        {
            StorageError = "Не удалось прочитать данные этого браузера. Они не были перезаписаны. Скачай резервную копию перед сбросом.";
        }
    }

    private PlatformData Parse(string json)
    {
        PlatformData value = JsonSerializer.Deserialize<PlatformData>(json, options) ?? throw new JsonException();
        if (value.SchemaVersion != 1 || value.Learners == null || value.Learners.Count == 0 || value.Courses == null || value.Lessons == null || value.Questions == null || value.Attempts == null || value.Enrollments == null)
            throw new InvalidDataException();
        return value;
    }

    protected override void Persist(PlatformData next)
    {
        if (StorageError != "") throw new InvalidOperationException(StorageError);
        try { js.InvokeVoid("cursorStorage.write", JsonSerializer.Serialize(next, options)); }
        catch (JSException) { throw new InvalidOperationException("Не удалось сохранить данные в браузере. Возможно, хранилище заполнено или заблокировано. Освободи место либо разреши хранение данных для сайта."); }
    }

    [JSInvokable]
    public void ReloadFromBrowser()
    {
        try
        {
            string? json = js.Invoke<string?>("cursorStorage.read");
            if (json != null) data = Parse(json);
            NotifyChanged();
        }
        catch (Exception ex) when (ex is JSException || ex is JsonException || ex is InvalidDataException) { Console.Error.WriteLine("Не удалось обновить данные другой вкладки."); }
    }
}
