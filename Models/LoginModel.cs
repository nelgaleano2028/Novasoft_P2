using System.Text.Json.Serialization;

namespace WSR.Models;

public class LoginModel
{
    public string UserLogin { get; set; } = "pruebaTecnica";
    public string Password { get; set; } = "P@ssw0rd";
    public string ConnectionName { get; set; } = "DataPower";
}

public class LoginResponse
{
    [JsonPropertyName("token")]
    public string Token { get; set; }
    
    [JsonPropertyName("expiration")]
    public string Expiration { get; set; }
}