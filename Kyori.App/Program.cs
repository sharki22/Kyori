using Kyori.Core;

namespace Kyori.App;


internal class Program
{

  static void Main()
  {
    Menu();
  }


  static void Menu()
  {
    Console.WriteLine("1. Encode file");
    Console.WriteLine("2. Decode file");
    string? choice = Console.ReadLine()?.Trim().ToLowerInvariant();
    switch (choice)
    {
      case "1":
      case "encode":
        {
          Console.WriteLine("Enter file path you want to encode");
          var inputPath = Console.ReadLine();
          if (string.IsNullOrWhiteSpace(inputPath))
          {
            Console.WriteLine("Invalid input path");
            break;
          }

          Console.WriteLine("Enter save location");
          var save = ResolveOutputPath(Console.ReadLine(), "Encoded.sakura");
          try
          {
            var kyori = new Archiver();
            kyori.Encode(inputPath);
            kyori.SaveToFile(save);
            Console.WriteLine($"File was saved to: {save}");
          }
          catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
          {
            Console.WriteLine($"Failed to encode file: {ex.Message}");
          }
          break;
        }
      case "2":
      case "decode":
        {
          Console.WriteLine("Enter file path you want to decode");
          var inputPath = Console.ReadLine();
          if (string.IsNullOrWhiteSpace(inputPath))
          {
            Console.WriteLine("Invalid input path");
            break;
          }

          Console.WriteLine("Enter save location");
          var save = ResolveOutputPath(Console.ReadLine(), "Decoded.txt");
          try
          {
            var kyori = new Archiver();
            kyori.Decode(inputPath);
            kyori.SaveToFile(save);
            Console.WriteLine($"File was saved to: {save}");
          }
          catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
          {
            Console.WriteLine($"Failed to decode file: {ex.Message}");
          }
          break;
        }
      default:
        Console.WriteLine("Unknown option");
        break;
    }
  }

  static string ResolveOutputPath(string? location, string defaultFileName)
  {
    if (string.IsNullOrWhiteSpace(location))
      return defaultFileName;

    location = location.Trim();
    if (Directory.Exists(location) || Path.EndsInDirectorySeparator(location))
      return Path.Combine(location, defaultFileName);

    return location;
  }

}
