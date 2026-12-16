using System.Text.Json;

namespace LearningPlatform.Core;

public class JsonLearningService : LearningServiceBase
{
    private readonly string path;

    public JsonLearningService(string path, bool seed = true)
    {
        this.path = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(this.path)!);
        if (File.Exists(this.path))
        {
            try
            {
                data = JsonSerializer.Deserialize<PlatformData>(File.ReadAllText(this.path), options)
                    ?? throw new JsonException("Пустые данные.");
                if (data.SchemaVersion != 1) throw new JsonException("Неизвестная версия данных.");
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException("Не удалось прочитать данные. Исходный файл сохранён. Проверьте копию platform.json.bak.", ex);
            }
        }
        else
        {
            data = seed ? SeedData.Create() : new PlatformData();
            Persist(data);
        }
    }

    protected override void Persist(PlatformData next)
    {
        string temporary = path + ".tmp";
        try
        {
            File.WriteAllText(temporary, JsonSerializer.Serialize(next, options));
            if (File.Exists(path)) File.Copy(path, path + ".bak", true);
            File.Move(temporary, path, true);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }

}

