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
    public void TestGetConnection()
    {
        //Arrenge
       bool expected = true;

        //Act
        bool actual = _client.Connect(hostName, portnumber, username, password);
        //Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void TestSendCommand()
    {
        //arrenge
        _client.Connect(hostName, portnumber, username, password);
        string expectedStart = "215";
        
        //act
        string actual = _client.SendCommand("List");
        
        Assert.StartsWith(expectedStart, actual);
    }

    [Fact]
    public void TestReadMulipleLines()
    {
        //Arrenge
        _client.Connect(hostName, portnumber, username, password);
        List<string> groups=new List<string>();
        
        //Act
        
        string command = _client.SendCommand("List");
        string expectedStart = "215";
        if (command.StartsWith(expectedStart))
        {
            groups = _client.ReadMultiLineResponse();
        }
        
        //Assert
        Assert.NotEmpty(groups);
    }

 
}