// See https://aka.ms/new-console-template for more information
using Hasher;

Console.WriteLine("Type string to hash:");
var input = Console.ReadLine();
Console.WriteLine("Hashing...");
var hash = new GenerateHashService().GenerateMD5(input);
Console.WriteLine($"Hash: {hash}");
Console.WriteLine("Enter to close.");
Console.ReadLine();
