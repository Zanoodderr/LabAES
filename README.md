# AES-256-CFB8 Lab

A simple C# console application that demonstrates symmetric encryption and decryption using AES-256 in CFB8 (Cipher Feedback) mode.

## Features

- Generates a random 256-bit key and a 128-bit initialization vector (IV).
- Encrypts and decrypts UTF-8 text without padding.
- Displays ciphertext in Base64 and measures execution time.
- Verifies the result using a NIST AES-256-CFB8 test vector.

## How to run

Requires the .NET SDK (tested with .NET 11). No external packages are needed.

```bash
dotnet run -c Release
```

## Example output

```text
NIST AES-256-CFB8 Test
--------------------------------------------------
Key size: 256 bits
Original:  6BC1BEE22E409F96E93D7E117393172A
Expected:  DC1F1A8520A64DB55FCC8AC554844E88
Encrypted: DC1F1A8520A64DB55FCC8AC554844E88
Decrypted: 6BC1BEE22E409F96E93D7E117393172A
Encryption test: PASSED
Decryption test: PASSED
NIST test: PASSED
--------------------------------------------------

Enter message: Поставте 60, будь ласка 

AES-256-CFB8
--------------------------------------------------
Key size: 256 bits
IV: DF2363A1CFE28AF6778845DBE3107A08

Original message: Поставте 60, будь ласка
Encrypted message: QUntYJPszwEDMIVJ8OUGcIs+91XgghxlAQ5LM4jPmSDpcOKvM5zUkQ==
Decrypted message: Поставте 60, будь ласка

Original size: 40 bytes
Encrypted size: 40 bytes
Encryption time: 0,3382 ms
Decryption time: 0,0946 ms

Verification: PASSED
```

Ciphertext and execution times may vary between runs.
