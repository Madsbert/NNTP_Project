using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Newtonsoft.Json;
using NNTP_Project.Model;

namespace NNTP_Project.View;
/// <summary>
/// Class to handle the newsfeed screen logic
/// </summary>
public partial class NewsFeed : Window
{
    private NNTPClient _client;
    private UserSettings _settings = new UserSettings();
    private string settingsPath = Path.Combine(AppContext.BaseDirectory, "UserSettings.json");
    public NewsFeed(NNTPClient client, UserSettings settings)
    {
        InitializeComponent();
        _client = client;
        // Run after UI is ready
        this.Opened += async (_, _) => await GetGroupsAsync();
        _settings = settings;
    }
    
    
/// <summary>
/// Method to get the groups and add them to the ui
/// and make buttons to be able to choose the group
/// and make buttons if you would like to choose favorit
/// </summary>
    private async Task GetGroupsAsync()
    {
        try
        {
            string response = await _client.SendCommandAsync("LIST");
            
            if (response != null && response.StartsWith("215"))
            {
                List<string> groups = await _client.ReadMultiLineResponse();
                List<string> favoritGroups = LoadFavoriteGroups();
                
                GroupPanel.Children.Clear();
                
                foreach (string group in groups)
                {
                    string groupName = group.Split(' ')[0];
                    bool isFavorite = favoritGroups.Contains(groupName);
                    
                    StackPanel panel = new StackPanel()
                    {
                        Orientation = Orientation.Horizontal
                    };
                    
                    //group button
                    Button groupButton = new Button()
                    {
                        Content = groupName,
                        Margin = new Thickness(5),
                        Background = Brushes.Transparent,
                    };
                    
                    groupButton.Click += async (s, e) => await GetHeadersAsync(groupName);
                    panel.Children.Add(groupButton);
                    
                    
                    //favorite button
                    Button favoriteBtn = new Button
                    {
                        Content = isFavorite ? "★" : "☆",
                        Foreground = isFavorite ? Brushes.Gold : Brushes.Gray,
                        Width = 30,
                        Height = 30,
                        Background = Brushes.Transparent,
                    };

                    favoriteBtn.Click += (s, e) =>
                    {
                        ToggleFavorite(groupName, favoriteBtn);
                        favoriteBtn.Content = _settings.FavoriteGroups.Contains(groupName) ? "★" : "☆";
                    };
                    panel.Children.Add(favoriteBtn);
                    
                    
                    //favorit up top
                    if (isFavorite)
                        GroupPanel.Children.Insert(0, panel);
                    else
                        GroupPanel.Children.Add(panel);
                }
                
            }
            else
            {
                var errorLabel = new Label { Content = "Failed to get Groups: " + response };
                GroupPanel.Children.Add(errorLabel);
            }
        }
        catch(Exception ex)
        {
            var errorLabel = new Label { Content = "Error: " + ex.Message };
            GroupPanel.Children.Add(errorLabel);
        }
    }
/// <summary>
/// MEthod to write a group name directly
/// </summary>
/// <param name="sender"></param>
/// <param name="e"></param>
    private async void TypeBox_KeyUp(object? sender, Avalonia.Input.KeyEventArgs e)
    {
        if (e.Key == Avalonia.Input.Key.Enter)
        {
            if (!string.IsNullOrWhiteSpace(SearchBox.Text))
            {
                await GetHeadersAsync(SearchBox.Text);
            }
        }
    }
    

    /// <summary>
/// method to add the article headers to the ui. and add a postbutton if the user would like to post in the group
/// and buttons to choose the articles the user wants to read
/// </summary>
/// <param name="group"></param>
    private async Task GetHeadersAsync(string group)
    {
        string response = await _client.SendCommandAsync($"GROUP {group}");
        
        if (response != null && response.StartsWith("211"))
        {
            HeaderPanel.Children.Clear();
            var responseParts = response.Trim().Split(' ');
            int startValueOfArticles = int.Parse(responseParts[2]);
            int endValueOfArticles = int.Parse(responseParts[3]);

            //if there are more than 50 articles only get the last 200
            int actualStart = Math.Max(startValueOfArticles, endValueOfArticles - 200);

            string xoverCommand = await _client.SendCommandAsync($"XOVER {actualStart}-{endValueOfArticles}");

            Button postBtn = new Button()
            {
                Content = "Post to this group",
                Margin = new Thickness(5),
                FontSize = 16,
                
            };
            postBtn.Click += (s, e) => PostArticle(group);
            HeaderPanel.Children.Add(postBtn);

            if (xoverCommand != null && xoverCommand.StartsWith("224"))
            {
                List<string> headers = await _client.ReadMultiLineResponse();
                
                Dictionary<string, int> latestArticles = new Dictionary<string, int>();

                //this makes sure we use the latest article on the subject
                foreach (string header in headers)
                {
                    string[] parts = header.Split('\t');
                    if (parts.Length >= 2)
                    {
                        string subject = parts[1];
                        int articleNumber = int.Parse(parts[0]);

                        // Overwrite if seen before — keeps the last article with that subject
                        latestArticles[subject] = articleNumber;

                    }
                } 
                
                //goes through the articles
                foreach (var kvp in latestArticles)
                {
                        string subject = kvp.Key;
                        int articleNumber = kvp.Value;

                        Button button = new Button()
                        {
                            Content = subject,
                            Margin = new Thickness(5),
                            Background = Brushes.Transparent
                        };
                        button.Click += async (s, e) => await getArticleAsync(articleNumber);
                        HeaderPanel.Children.Add(button);
                }
                    
            }
            else
            {
                HeaderPanel.Children.Clear();
                var errorLabel1 = new Label { Content = "Failed to get Headers: " + response };
                HeaderPanel.Children.Add(errorLabel1);
            }
        }
        else
        {
            HeaderPanel.Children.Clear();
            var errorLabel = new Label { Content = "Failed to get Headers: " + response };
            HeaderPanel.Children.Add(errorLabel);
        }
        
    }
/// <summary>
/// Method to get the article information
/// </summary>
/// <param name="articleNumber"></param>
    private async Task getArticleAsync(int articleNumber)
    {
        string response = await _client.SendCommandAsync($"ARTICLE {articleNumber}");
        if (response != null && response.StartsWith("220"))
        {
            List<string> articleLines = await _client.ReadMultiLineResponse();
            
            ContentPanel.Children.Clear();
            foreach (string line in articleLines)
            {
                Label articleLabel = new Label()
                {
                    Content = line,
                    Margin = new Thickness(5)
                };
                ContentPanel.Children.Add(articleLabel);

            }
        }
    }

/// <summary>
/// shift window to post
/// </summary>
/// <param name="groupName"></param>
    private void PostArticle(string groupName)
    {
        var postScreenWindow = new PostScreen(_client, groupName);
        postScreenWindow.Show();
        
    }
    /// <summary>
    /// adds the group to a json to save favorite group
    /// </summary>
    /// <param name="groupName"></param>
    /// <param name="favoriteBtn"></param>
    private void ToggleFavorite(string groupName, Button favoriteBtn)
    {
        if (!_settings.FavoriteGroups.Contains(groupName))
        {
            _settings.FavoriteGroups.Add(groupName);
            favoriteBtn.Content = "★";
            favoriteBtn.Foreground = Brushes.Gold;
        }
        else
        {
            _settings.FavoriteGroups.Remove(groupName);
            favoriteBtn.Content = "☆";
            favoriteBtn.Foreground = Brushes.Gray;
        }

        File.WriteAllText(settingsPath, JsonConvert.SerializeObject(_settings, Formatting.Indented));
    }
    
    
    /// <summary>
    /// load the favorite groups from the json file
    /// </summary>
    /// <returns></returns>
    private List <string> LoadFavoriteGroups()
    {
        try
        {
            if (!File.Exists(settingsPath))
                return new List<string>();

            string json = File.ReadAllText(settingsPath);
            var userSettings = JsonConvert.DeserializeObject<UserSettings>(json);

            if (userSettings != null && userSettings.FavoriteGroups != null)
                return userSettings.FavoriteGroups;

            return new List<string>();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error loading favorite groups: " + ex.Message);
            return new List<string>();
        }
        
    }

    
    
    
    
}