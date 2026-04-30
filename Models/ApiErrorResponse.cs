using System.Text.Json.Serialization;

namespace WSR.Models;

public class ApiErrorResponse
{
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("status")]
    public int Status { get; set; }

    [JsonPropertyName("traceId")]
    public string? TraceId { get; set; }

    [JsonPropertyName("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}

public class ErrorDetail
{
    [JsonPropertyName("codigo")]
    public string? Codigo { get; set; }

    [JsonPropertyName("mensaje")]
    public string? Mensaje { get; set; }
}
