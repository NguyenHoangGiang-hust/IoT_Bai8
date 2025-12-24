using System.Text.Json;

public class JsonDataService
{
    private readonly string _dataPath = "Data";

    public JsonDataService()
    {
        if (!Directory.Exists(_dataPath))
            Directory.CreateDirectory(_dataPath);
    }

    public List<T> Read<T>(string fileName)
    {
        var path = Path.Combine(_dataPath, fileName);

        if (!File.Exists(path))
            return new List<T>();

        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
    }

    public void Write<T>(string fileName, List<T> data)
    {
        var path = Path.Combine(_dataPath, fileName);
        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(path, json);
    }
}
