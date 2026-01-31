using System.Text.Json.Serialization;

public class SeadoxResponse
{
    [JsonPropertyName("total")] public int Total { get; set; }
    [JsonPropertyName("data")] public List<SeadoxDocument>? Data { get; set; }
}

public class SeadoxDocument
{
    [JsonPropertyName("coverUrl")] public string? CoverUrl { get; set; }
    [JsonPropertyName("createdAt")] public DateTime CreatedAt { get; set; }
    [JsonPropertyName("description")] public string? Description { get; set; }
    [JsonPropertyName("id")] public string? Id { get; set; }
    [JsonPropertyName("isIndexed")] public bool? IsIndexed { get; set; }
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("ownerId")] public string? Ownerid { get; set; }
    [JsonPropertyName("parentId")] public string? ParentId { get; set; }
    [JsonPropertyName("updatedAt")] public DateTime UpdatedAt { get; set; }
}