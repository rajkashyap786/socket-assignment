using System.Security.Cryptography;
using System.Text;

public static class CryptoHelper
{
    private static byte[] DeriveKey(string passphrase) => SHA256.HashData(Encoding.UTF8.GetBytes(passphrase));

    public static string Encrypt(string plainText, string passphrase)
    {
        using var aes = Aes.Create();
        aes.Key = DeriveKey(passphrase);
        aes.GenerateIV();
        byte[] cipher = aes.EncryptCbc(Encoding.UTF8.GetBytes(plainText), aes.IV);

        byte[] result = new byte[aes.IV.Length + cipher.Length];
        Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
        Buffer.BlockCopy(cipher, 0, result, aes.IV.Length, cipher.Length);
        return Convert.ToBase64String(result);
    }

    public static string Decrypt(string base64Text, string passphrase)
    {
        byte[] all = Convert.FromBase64String(base64Text);
        byte[] iv = all[..16];
        byte[] cipher = all[16..];

        using var aes = Aes.Create();
        aes.Key = DeriveKey(passphrase);

        byte[] plain = aes.DecryptCbc(cipher, iv);
        return Encoding.UTF8.GetString(plain);
    }
}