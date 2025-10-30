using System;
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
    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        
        string hostName = HostNameTextBox.Text;
        bool success = int.TryParse(PortNumberBox.Text, out int portnumber);
        string username = UsernameTextBox.Text;
        string password = PasswordTextBox.Text;

        // string hostName = "news.sunsite.dk";
        // int portnumber = 119;
        // string username = "madber02@easv365.dk";
        // string password = "a9ba9b";
        bool rememberMe = RememberMeChekBox.IsChecked??false;
        
       bool loginSuccesful = _client.Connect(hostName, portnumber, username, password);

       if (rememberMe)
       {
           var userSettings = new UserSettings
           {
               Hostname = hostName,
               Port = portnumber,
               Username = username,
               Password = password,
           };
           
           string json = JsonConvert.SerializeObject(userSettings, Formatting.Indented);
           System.IO.File.WriteAllText(settingsPath, json);
           
       }
       
       if (loginSuccesful)
       {
           shiftScene();
       }
       else
       {
           Console.WriteLine("Login failed");
       }
    }

/// <summary>
/// Method to shift to the newsfeed scene
/// </summary>
    private void shiftScene()
    {
        var newsfeedWindow = new NewsFeed(_client);
        newsfeedWindow.Show();
        this.Close();
    }

    private void LoadLoginData()
    {
        try
        {
            if (!File.Exists("UserSettings.Json"))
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