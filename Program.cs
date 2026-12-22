using System;
using System.Text;
using System.Diagnostics;
using System.Security.Cryptography;

class Program
{
    static void Main()
    {
        RunTest();
        Console.Write("Enter message: ");
        string message = Console.ReadLine() ?? "";

        // Generate a random key and IV
        byte[] key = RandomNumberGenerator.GetBytes(32);
        byte[] iv = RandomNumberGenerator.GetBytes(16);

        byte[] data = Encoding.UTF8.GetBytes(message);

        Stopwatch timer = Stopwatch.StartNew();

        byte[] encrypted = Encrypt(data, key, iv);

        timer.Stop();
        double encryptionTime = timer.Elapsed.TotalMilliseconds;

        timer.Restart();

        byte[] decrypted = Decrypt(encrypted, key, iv);

        timer.Stop();
        double decryptionTime = timer.Elapsed.TotalMilliseconds;

        string restored = Encoding.UTF8.GetString(decrypted);

        Console.WriteLine("\nAES-256-CFB8");
        Console.WriteLine(new string('-', 50));

        Console.WriteLine($"Key size: {key.Length * 8} bits");
        Console.WriteLine($"IV: {Convert.ToHexString(iv)}");

        Console.WriteLine($"\nOriginal message: {message}");
        Console.WriteLine($"Encrypted message: {Convert.ToBase64String(encrypted)}");
        Console.WriteLine($"Decrypted message: {restored}");

        Console.WriteLine($"\nOriginal size: {data.Length} bytes");
        Console.WriteLine($"Encrypted size: {encrypted.Length} bytes");

        Console.WriteLine($"Encryption time: {encryptionTime:F4} ms");
        Console.WriteLine($"Decryption time: {decryptionTime:F4} ms");

        Console.WriteLine(
            message == restored
                ? "\nVerification: PASSED"
                : "\nVerification: FAILED"
        );
    }

    // Encrypt data in CFB8 mode
    static byte[] Encrypt(byte[] data, byte[] key, byte[] iv)
    {
        using Aes aes = Aes.Create();

        aes.Key = key;
        aes.Mode = CipherMode.CFB;

        return aes.EncryptCfb(data, iv, PaddingMode.None, 8);
    }

    // Decrypt data in CFB8 mode
    static byte[] Decrypt(byte[] data, byte[] key, byte[] iv)
    {
        using Aes aes = Aes.Create();

        aes.Key = key;
        aes.Mode = CipherMode.CFB;

        return aes.DecryptCfb(data, iv, PaddingMode.None, 8);
    }
}