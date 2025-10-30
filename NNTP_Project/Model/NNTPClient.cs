using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace NNTP_Project.Model;

/// <summary>
/// class to hold the information about the connection object
/// and handle the logic for doing things with it 
/// </summary>
public class NNTPClient
{
    private TcpClient _client;
    private StreamReader _reader;
    private StreamWriter _writer;

    
    /// <summary>
    /// Method to connect to the client
    /// </summary>
    /// <param name="host"></param>
    /// <param name="port"></param>
    /// <param name="username"></param>
    /// <param name="password"></param>
    /// <returns></returns>
    public async Task<bool> ConnectAsync(string host, int port, string username, string password)
    {
        
        try
        {
            _client = new TcpClient();
            await _client.ConnectAsync(host, port);

            var stream = _client.GetStream();
            _reader = new StreamReader(stream, Encoding.ASCII);
            _writer = new StreamWriter(stream, Encoding.ASCII)
            {
                NewLine = "\r\n",
                AutoFlush = true
            };

            string response = _reader.ReadLine();
            Console.WriteLine("Server greeting: " + response);


            // Checks if connection successful
            if (response == null || !response.StartsWith("200"))
            {
                Console.WriteLine("Connection failed");
                return false;
            }
            
            string userResponse = await SendCommandAsync("AUTHINFO USER " + username);
            Console.WriteLine("USER response: " + userResponse);
            
            if (userResponse != null && userResponse.StartsWith("381"))
            {
                Console.WriteLine("Username accepted, sending password...");
                string passResponse = await SendCommandAsync("AUTHINFO PASS " + password);
                Console.WriteLine("PASS response: " + passResponse);

                if (passResponse != null && passResponse.StartsWith("281"))
                {
                    Console.WriteLine("Authentication successful!");
                    return true;
                }
                else
                {
                    Console.WriteLine("Password authentication failed");
                    return false;
                }
            }
            else
            {
                Console.WriteLine("Username authentication failed");
                return false;
            }

            
        }
        catch (Exception ex)
        {
            Console.WriteLine("Connection error" + ex.Message);
            return false;
        }


    }
    
    
    /// <summary>
    /// method to send a command
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    public async Task<string> SendCommandAsync(string command)
    {
        await _writer.WriteLineAsync(command);
        return await _reader.ReadLineAsync();
        
    }
    
    /// <summary>
    /// Method to read multiple lines
    /// </summary>
    /// <returns></returns>
    public async Task<List<string>> ReadMultiLineResponse()
    {
        var lines = new List<string>();
        
        string line;
        while ((line = await _reader.ReadLineAsync()) != null)
        {
            if (line == ".") // NNTP uses single dot to end multi-line responses
                break;
                
            // Handle ".." escaping (NNTP escapes dots at beginning of line)
            if (line.StartsWith(".."))
                line = line.Substring(1);
                
            lines.Add(line);
        }
        return lines;
        
    }
    
    
    /// <summary>
    /// method to post article
    /// </summary>
    /// <param name="articleLines"></param>
    /// <returns></returns>
    public async Task<string> PostArticleAsync(List<string> articleLines)
    {
        string response = await SendCommandAsync("POST");

        if (response == null || !response.StartsWith("340"))
            return response ?? "No response from server";

        //send article line for line
        foreach (string line in articleLines)
        {
            // NNTP protocol: lines starting with '.' must be escaped by adding an extra '.'
            // This prevents the server from interpreting article content as protocol commands
            // Example: ".test" becomes "..test" to be transmitted safely
            string safeLine = line.StartsWith(".") ? "." + line : line;
            await _writer.WriteLineAsync(safeLine);
        }

        //end of article
        await _writer.WriteLineAsync(".");
        await _writer.FlushAsync();

        
        string finalResponse = await _reader.ReadLineAsync();
        return finalResponse;
    }

    
    
    
}