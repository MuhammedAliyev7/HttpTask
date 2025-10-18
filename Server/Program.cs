using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using Server.Models;
namespace Server;
class Server
{
    private const int Port = 12345;

    static async Task Main()
    {
        var listener = new TcpListener(IPAddress.Any, Port);
        listener.Start();
        Console.WriteLine($"[SERVER] Listening on port {Port}");

        while (true)
        {
            var client = await listener.AcceptTcpClientAsync();
            Console.WriteLine("[SERVER] Client connected.");
            _ = Task.Run(() => HandleClient(client));
        }
    }

    static async Task HandleClient(TcpClient client)
    {
        using var stream = client.GetStream();
        using var reader = new StreamReader(stream);
        using var writer = new StreamWriter(stream) { AutoFlush = true };

        try
        {
            using var db = new CacheDbContext();

            string? input;
            while ((input = await reader.ReadLineAsync()) != null)
            {
                Console.WriteLine("[SERVER] Received: " + input);

                var parts = input.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 0)
                {
                    await writer.WriteLineAsync("ERROR Empty command");
                    continue;
                }

                var command = parts[0].ToUpperInvariant();

                if (command == "PUT" && parts.Length == 3)
                {
                    var key = parts[1];
                    var value = parts[2];

                    var existing = await db.CacheItems.FindAsync(key);
                    if (existing != null)
                    {
                        existing.Value = value;
                        db.CacheItems.Update(existing);
                    }
                    else
                    {
                        db.CacheItems.Add(new CacheItem { Key = key, Value = value });
                    }

                    await db.SaveChangesAsync();
                    await writer.WriteLineAsync("STORED");
                }
                else if (command == "GET" && parts.Length == 2)
                {
                    var key = parts[1];
                    var item = await db.CacheItems.FindAsync(key);

                    if (item != null)
                        await writer.WriteLineAsync("FOUND " + item.Value);
                    else
                        await writer.WriteLineAsync("NOTFOUND");
                }
                else
                {
                    await writer.WriteLineAsync("ERROR Unknown command");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("[SERVER ERROR] " + ex.Message);
        }
        finally
        {
            client.Close();
            Console.WriteLine("[SERVER] Client disconnected.");
        }
    }
}
