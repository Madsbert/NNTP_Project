using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using Avalonia.Controls;
using Avalonia.Interactivity;
using NNTP_Project.View;
using NNTP_Project.Model;
using Newtonsoft.Json;

namespace NNTP_Project.View;
/// <summary>
/// class to handle the Login screen logic
/// </summary>
public partial class LoginScreen : Window
{
    
    private string settingsPath = Path.Combine(AppContext.BaseDirectory, "UserSettings.json");
    public  NNTPClient _client = new NNTPClient();
    public LoginScreen()
    {
        InitializeComponent();
        LoadLoginData();
    }
/// <summary>
/// button logic for the login button
/// </summary>
/// <param name="sender"></param>
/// <param name="e"></param>
    private async void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        
        string hostName = HostNameTextBox.Text;
        bool success = int.TryParse(PortNumberBox.Text, out int portnumber);
        string username = UsernameTextBox.Text;
        string password = PasswordTextBox.Text;
        
        bool rememberMe = RememberMeCheckBox.IsChecked??false;
        
       bool loginSuccesful = await _client.ConnectAsync(hostName, portnumber, username, password);
       UserSettings userSettings =  new UserSettings();
       if (rememberMe)
       {
           userSettings.Password = password;
           userSettings.Port = portnumber;
           userSettings.Username = username;
           userSettings.Hostname = hostName;
           
           string json = JsonConvert.SerializeObject(userSettings, Formatting.Indented);
           System.IO.File.WriteAllText(settingsPath, json);
           
       }
       
       if (loginSuccesful)
       {
           shiftScene(userSettings);
       }
       else
       {
           Console.WriteLine("Login failed");
           
       }
    }

/// <summary>
/// Method to shift to the newsfeed scene
/// </summary>
    private void shiftScene(UserSettings userSettings)
    {
        var newsfeedWindow = new NewsFeed(_client, userSettings);
        newsfeedWindow.Show();
        this.Close();
    }

/// <summary>
/// loads data from json and inserts it into the boxes on the login screen
/// </summary>
    private void LoadLoginData()
    {
        try
        {
            if (!File.Exists(settingsPath))
            {
                return;
            }
            
            
            string json = File.ReadAllText(settingsPath);
            var userSettings = JsonConvert.DeserializeObject<UserSettings>(json);
            if (userSettings != null)
            {
                HostNameTextBox.Text = userSettings.Hostname;
                PortNumberBox.Text = userSettings.Port.ToString();
                UsernameTextBox.Text = userSettings.Username;
                PasswordTextBox.Text = userSettings.Password;
            }

        }
        catch (Exception e)
        {
            Console.WriteLine("Error loading user settings" + e.Message);
            
        }
        
    }

   
    
    
}