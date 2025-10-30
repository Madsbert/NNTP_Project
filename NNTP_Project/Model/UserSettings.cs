using System.Collections.Generic;
using Newtonsoft.Json;
namespace NNTP_Project.Model;

/// <summary>
/// class to hold information
/// </summary>
public class UserSettings
{
    
    [JsonProperty("hostname")]
    public string Hostname { get; set; }
    [JsonProperty("port")]
    public int Port { get; set; }
    [JsonProperty("username")]
    public string Username { get; set; }
    [JsonProperty("password")]
    public string Password { get; set; }

    [JsonProperty("favoriteGroups")] 
    public List<string> FavoriteGroups { get; set; } = new List<string>();


}