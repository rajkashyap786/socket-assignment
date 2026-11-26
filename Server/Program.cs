using System.Net;
using System.Net.Sockets;
using System.Text;

string ip = Ask("Server IP to listen on", "127.0.0.1");
int port = int.Parse(Ask("Port", "5000"));
string key = Ask("Shared encryption passphrase", "my-secret-key");

var collection = new Dictionary<string, Dictionary<string, int>>
{
    ["SetA"] = new() { ["One"] = 1, ["Two"] = 2 },
    ["SetB"] = new() { ["Three"] = 3, ["Four"] = 4 },
    ["SetC"] = new() { ["Five"] = 5, ["Six"] = 6 },
    ["SetD"] = new() { ["Seven"] = 7, ["Eight"] = 8 },
    ["SetE"] = new() { ["Nine"] = 9, ["Ten"] = 10 },
};

var listener = new TcpListener(IPAddress.Parse(ip), port);
listener.Start();
Console.WriteLine($"Server listening on {ip}:{port} ...");

while (true)
{
    TcpClient client = await listener.AcceptTcpClientAsync();
    _ = Task.Run(() => HandleClientAsync(client));
}

async Task HandleClientAsync(TcpClient client)
{
    string who = client.Client.RemoteEndPoint?.ToString() ?? "unknown";
    Console.WriteLine($"[+] Client connected: {who}");

    try
    {
        using (client)
        {
            var enc = new UTF8Encoding(false);
            var stream = client.GetStream();
            using var reader = new StreamReader(stream, enc);
            using var writer = new StreamWriter(stream, enc) { AutoFlush = true };

            string? line = await reader.ReadLineAsync();
            if (line == null) return;

            string request = CryptoHelper.Decrypt(line, key);
            Console.WriteLine($"[Server] Received encrypted : {line}");
            Console.WriteLine($"[Server] Decrypted          : {request}");

            int dash = request.IndexOf('-');
            string? setName = dash > 0 ? request[..dash].Trim() : null;
            string? itemName = dash > 0 ? request[(dash + 1)..].Trim() : null;

            if (setName != null && itemName != null &&
                collection.TryGetValue(setName, out var subset) &&
                subset.TryGetValue(itemName, out int n))
            {
                for (int i = 0; i < n; i++)
                {
                    string time = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                    string encTime = CryptoHelper.Encrypt(time, key);

                    Console.WriteLine($"[Server] Sending plain: {time} -> encrypted: {encTime}");

                    await writer.WriteLineAsync(encTime);

                    if (i < n - 1) await Task.Delay(1000);
                }
            }
            else
            {
                await writer.WriteLineAsync(CryptoHelper.Encrypt("EMPTY", key));
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[!] Error with {who}: {ex.Message}");
    }
    Console.WriteLine($"[-] Client disconnected: {who}");
}

static string Ask(string prompt, string def)
{
    Console.Write($"{prompt} [{def}]: ");

    string? s = Console.ReadLine();

    return string.IsNullOrWhiteSpace(s) ? def : s.Trim();
}