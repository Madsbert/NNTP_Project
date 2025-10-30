using Avalonia.Controls;
using NNTP_Project.Model;
using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace NNTP_Project.View;
/// <summary>
/// class to handle the postscreen logic
/// </summary>
public partial class PostScreen: Window
{
    private NNTPClient _client;
    private string _groupName;
    
    public PostScreen(NNTPClient client,  string groupName)
    {
        InitializeComponent();
        _client = client;
        _groupName = groupName;
        
        this.Title = $"Post to {_groupName}";
    }

    /// <summary>
    /// button logic to post an article in a group
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private async void PostButton_Click(object sender, RoutedEventArgs e)
    {
        var article = new List<string>
        {
            $"From: {AuthorTextBox.Text}",
            $"Newsgroups: {_groupName}",
            $"Subject: {SubjectTextBox.Text}",
            $"Date: {DateTime.Now.ToString("r")}",
            "Content-Type: text/plain; charset=utf-8",
            ""
        };

        
        // Split the content text into individual lines for proper transmission
        // Handles different line ending formats: Windows (\r\n)
        string[] contentLines = ContentTextBox.Text.Split(new[] { "\r\n" }, StringSplitOptions.None);
        article.AddRange(contentLines);

        string result = await _client.PostArticleAsync(article);

        if (result != null && result.StartsWith("240"))
        {
            Console.WriteLine("Article posted successfully!");
            
            // Brief delay to allow user to see success feedback, then close the window
            await System.Threading.Tasks.Task.Delay(1000);
            this.Close();
        }
        else
        {
            Console.WriteLine("Posting failed: " + result);
            StatusTextBlock.Text = "Posting failed: " + result;
        }
        
    }

    /// <summary>
    /// button logic to cancel post
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
    
    
    
}