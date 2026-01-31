using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Encodings.Web;

Console.Write("Введите название документа: ");
string prompt = Console.ReadLine() ?? "";

using HttpClient client = new HttpClient();
List<SeadoxDocument> allResults = new List<SeadoxDocument>();

int limit = 20;
int offset = 0;
bool fl = true;
string apiUrl = "https://seadox.ru/api";

try
{
    while (fl)
    {
        string url = $"{apiUrl}/seadocs?Prompt={Uri.EscapeDataString(prompt)}&Limit={limit}&Offset={offset}";
        var response = await client.GetFromJsonAsync<SeadoxResponse>(url);

        if (response?.Data != null && response.Data.Count > 0)
        {
            allResults.AddRange(response.Data);

            foreach (var doc in response.Data)
            {
                Console.WriteLine($"Найден документ: {doc.Name}");
            }

            if (response.Data.Count < limit || allResults.Count >= response.Total)
            {
                fl = false;
            }
            else
            {
                offset += limit;
            }
        }
        else
        {
            fl = false;
        }
    }

    string fileName = $"({prompt})_search_results.json";

    var options = new JsonSerializerOptions
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    string jsonString = JsonSerializer.Serialize(allResults, options);
    await File.WriteAllTextAsync(fileName, jsonString);

    Console.WriteLine("\n### Победа! ###");
    Console.WriteLine($"Всего найдено объектов: {allResults.Count}");
    Console.WriteLine($"Данные сохранены в файл: {fileName}");
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка при выполнении запроса: {ex.Message}");
}
