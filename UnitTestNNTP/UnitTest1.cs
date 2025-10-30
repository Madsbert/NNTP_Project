using NNTP_Project.Model;
namespace UnitTestNNTP;

public class UnitTest1
{
    //Arrenge
    private NNTPClient _client =  new NNTPClient();
    
    string hostName = "news.sunsite.dk";
    int portnumber = 119;
    string username = "madber02@easv365.dk";
    string password = "a9ba9b";

    [Fact]
    public async void TestGetConnection()
    {
        //Arrenge
       bool expected = true;

        //Act
        bool actual = await _client.ConnectAsync(hostName, portnumber, username, password);
        //Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public async void TestSendCommand()
    {
        //arrenge
        bool connected = await _client.ConnectAsync(hostName, portnumber, username, password);
        string expectedStart = "215";
        
        //act
        string actual = await _client.SendCommandAsync("List");
        
        Assert.StartsWith(expectedStart, actual);
    }

    [Fact]
    public async void TestReadMulipleLines()
    {
        //Arrenge
        bool connected = await _client.ConnectAsync(hostName, portnumber, username, password);
        List<string> groups=new List<string>();
        
        //Act
        
        string command = await _client.SendCommandAsync("List");
        string expectedStart = "215";
        if (command.StartsWith(expectedStart))
        {
            groups =await  _client.ReadMultiLineResponse();
        }
        
        //Assert
        Assert.NotEmpty(groups);
    }

 
}