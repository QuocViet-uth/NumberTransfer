using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Server
{
    static void Main()
    {
        TcpListener server = new TcpListener(IPAddress.Any, 9000);
        server.Start();
        Console.WriteLine("Server started. Waiting for client...");

        while (true)
        {
            TcpClient client = server.AcceptTcpClient();
            Console.WriteLine("Client connected!");

            NetworkStream stream = client.GetStream();

            byte[] buffer = new byte[1024];
            int count = stream.Read(buffer, 0, buffer.Length);
            string input = Encoding.UTF8.GetString(buffer, 0, count);

            string result = NumberToText(input.Trim());

            byte[] response = Encoding.UTF8.GetBytes(result);
            stream.Write(response, 0, response.Length);

            Console.WriteLine($"Received: {input}");
            Console.WriteLine($"Sent: {result}");

            client.Close();
        }
    }

    static string NumberToText(string number)
    {
        switch (number)
        {
            case "0": return "khong";
            case "1": return "mot";
            case "2": return "hai";
            case "3": return "ba";
            case "4": return "bon";
            case "5": return "nam";
            case "6": return "sau";
            case "7": return "bay";
            case "8": return "tam";
            case "9": return "chin";
            case "10": return "muoi";
            default: return "not valid";
        }
    }
}
