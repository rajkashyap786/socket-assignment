using System.Net.Sockets;
using System.Text;

string host = Ask("Server IP", "127.0.0.1");
int port = int.Parse(Ask("Port", "5000"));
string key = Ask("Shared encryption passphrase", "my-secret-key");
string message = Ask("String to send (e.g. SetA-Two)", "SetA-Two");

try
{
    using var client = new TcpClient();
    await client.ConnectAsync(host, port);

    var enc = new UTF8Encoding(false);
    var stream = client.GetStream();
    using var reader = new StreamReader(stream, enc);
    using var writer = new StreamWriter(stream, enc) { AutoFlush = true };

    string encryptedRequest = CryptoHelper.Encrypt(message, key);

    Console.WriteLine($"[Client] Original  : {message}");
    Console.WriteLine($"[Client] Encrypted : {encryptedRequest}");

    await writer.WriteLineAsync(encryptedRequest);

    string? line;
    while ((line = await reader.ReadLineAsync()) != null)
    {
        Console.WriteLine($"[Client] Received encrypted : {line}");
        Console.WriteLine($"[Client] Decrypted          : {CryptoHelper.Decrypt(line, key)}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

static string Ask(string prompt, string def)
{
    Console.Write($"{prompt} [{def}]: ");

    string? s = Console.ReadLine();
    return string.IsNullOrWhiteSpace(s) ? def : s.Trim();
}