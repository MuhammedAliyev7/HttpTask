using System;
using System.IO;
using System.Net.Sockets;
namespace Client;
class Client
{
    static void Main()
    {
        try
        {
            using var client = new TcpClient("127.0.0.1", 12345);
            using var stream = client.GetStream();
            using var reader = new StreamReader(stream);
            using var writer = new StreamWriter(stream) { AutoFlush = true };

            Console.WriteLine("[CLIENT] Connected to server.");
            Console.WriteLine("Type commands like: PUT key value or GET key");

            while (true)
            {
                Console.Write("> ");
                var input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                    continue;

                if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                    break;

                writer.WriteLine(input);
                string? response = reader.ReadLine();
                Console.WriteLine("Server: " + response);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("[CLIENT ERROR] " + ex.Message);
        }
    }
}
