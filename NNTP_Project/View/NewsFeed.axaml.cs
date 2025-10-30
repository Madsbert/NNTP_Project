using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using NNTP_Project.Model;

namespace NNTP_Project.View;
/// <summary>
/// Class to handle the newsfeed screen logic
/// </summary>
public partial class NewsFeed : Window
{
    private NNTPClient _client;
    
    public NewsFeed(NNTPClient client)
    {
        InitializeComponent();
        _client = client;
        GetGroups();
    }
/// <summary>
/// Method to get the groups and add them to the ui
/// and make buttons to be able choose the group
/// </summary>
    private void GetGroups()
    {
        try
        {
            string response = _client.SendCommand("List");

            if (response != null && response.StartsWith("215"))
            {
                List<string> groups = _client.ReadMultiLineResponse();
                foreach (string group in groups)
                {
                    string groupName = group.Split(' ')[0];
                    Button button = new Button()
                    {
                        Content = groupName,
                        Margin = new Thickness(5),
                        Background = Brushes.Transparent,
                    };
                    
                    button.Click += (s, e) => GetHeaders(groupName);
                    GroupPanel.Children.Add(button);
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
/// method to add the article headers to the ui. and add a postbutton if the user would like to post in the group
/// and buttons to choose the articles the user wants to read
/// </summary>
/// <param name="group"></param>
    private void GetHeaders(string group)
    {
        string response = _client.SendCommand($"GROUP {group}");
        
        if (response != null && response.StartsWith("211"))
        {
            HeaderPanel.Children.Clear();
            var responseParts = response.Trim().Split(' ');
            int startValueOfArticles = int.Parse(responseParts[2]);
            int endValueOfArticles = int.Parse(responseParts[3]);

            //if there are more than 50 articles only get the last 200
            int actualStart = Math.Max(startValueOfArticles, endValueOfArticles - 200);

            string xoverCommand = _client.SendCommand($"XOVER {actualStart}-{endValueOfArticles}");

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
                List<string> headers = _client.ReadMultiLineResponse();
                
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
                        button.Click += (s, e) => getArticle(articleNumber);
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
    private void getArticle(int articleNumber)
    {
        string response = _client.SendCommand($"ARTICLE {articleNumber}");
        if (response != null && response.StartsWith("220"))
        {
            List<string> articleLines = _client.ReadMultiLineResponse();
            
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

    private void PostArticle(string groupName)
    {
        var postScreenWindow = new PostScreen(_client, groupName);
        postScreenWindow.Show();
        
    }
    
    
    
    
}