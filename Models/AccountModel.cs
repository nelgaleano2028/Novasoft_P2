using System.Text.Json.Serialization;

namespace WSR.Models;

public class AccountModel
{
    [JsonPropertyName("codCli")]
    public string? CodCli { get; set; }
    
    [JsonPropertyName("tipIde")]
    public string? TipIde { get; set; }
    
    [JsonPropertyName("nitCli")]
    public string? NitCli { get; set; }
    
    [JsonPropertyName("digVer")]
    public string? DigVer { get; set; }
    
    [JsonPropertyName("nomCli")]
    public string? NomCli { get; set; }
    
    [JsonPropertyName("ap1Cli")]
    public string? Ap1Cli { get; set; }
    
    [JsonPropertyName("nom1Cli")]
    public string? Nom1Cli { get; set; }
    
    [JsonPropertyName("eMail")]
    public string? EMail { get; set; }
    
    [JsonPropertyName("tipPer")]
    public int TipPer { get; set; }
    
    [JsonPropertyName("codCiu")]
    public string? CodCiu { get; set; }
    
    [JsonPropertyName("codDep")]
    public string? CodDep { get; set; }
    
    [JsonPropertyName("codPai")]
    public string? CodPai { get; set; }
    
    [JsonPropertyName("di1Cli")]
    public string? Di1Cli { get; set; }
    
    [JsonPropertyName("di2Cli")]
    public string? Di2Cli { get; set; }
    
    [JsonPropertyName("te1Cli")]
    public string? Te1Cli { get; set; }
    
    [JsonPropertyName("tipCli")]
    public int TipCli { get; set; }
    
    [JsonPropertyName("fecIng")]
    public string? FecIng { get; set; }
    
    [JsonPropertyName("codCliExtr")]
    public string? CodCliExtr { get; set; }
    
    [JsonPropertyName("pagWeb")]
    public string? PagWeb { get; set; }
}