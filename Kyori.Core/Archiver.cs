using System.Text;

namespace Kyori.Core;



public class Archiver
{
  private const byte FormatVersion = 1;
  private static readonly byte[] Magic = "KYOR"u8.ToArray();
  private const int FrequencyCount = 256;
  private const long HeaderSize = 4 + 1 + 8 + FrequencyCount * 4;

  private readonly HuffmanTree _tree;

  private byte[]? _data;

  public void SavetoFile(string path)
  {
    if (_data == null) return;
    File.WriteAllBytes(path, _data);
  }

  public void SaveToFile(string path) => SavetoFile(path);

  public Archiver()
  {
    _tree = new();
  }

  public Archiver(HuffmanTree tree)
  {
    _tree = tree;
  }

  public void Encode(string path)
  {
    byte[] contents = File.ReadAllBytes(path);
    _tree.Build(contents);
    _data = BuildArchive(contents, _tree);
  }

  public void Encode(string inputPath, string archivePath)
  {
    byte[] contents = File.ReadAllBytes(inputPath);
    _tree.Build(contents);
    _data = BuildArchive(contents, _tree);
    File.WriteAllBytes(archivePath, _data);
  }

  public void Decode(string path)
  {
    byte[] archive = File.ReadAllBytes(path);
    if (archive.Length < HeaderSize)
      throw new InvalidDataException("Not a Kyori archive");

    using var stream = new MemoryStream(archive, writable: false);
    using var reader = new BinaryReader(stream, Encoding.UTF8, leaveOpen: true);

    byte[] magic = reader.ReadBytes(Magic.Length);
    if (!magic.AsSpan().SequenceEqual(Magic))
      throw new InvalidDataException("Not a Kyori archive");

    byte version = reader.ReadByte();
    if (version != FormatVersion)
      throw new InvalidDataException($"Unsupported archive version: {version}");

    long originalLength = reader.ReadInt64();
    if (originalLength < 0 || originalLength > int.MaxValue)
      throw new InvalidDataException("Invalid original length");

    var frequencies = new int[FrequencyCount];
    long totalFrequency = 0;
    for (int i = 0; i < FrequencyCount; i++)
    {
      frequencies[i] = reader.ReadInt32();
      if (frequencies[i] < 0)
        throw new InvalidDataException("Invalid frequency table");
      totalFrequency += frequencies[i];
    }

    if (totalFrequency != originalLength)
      throw new InvalidDataException("Frequency table does not match original length");

    int payloadOffset = checked(Magic.Length + 1 + 8 + FrequencyCount * 4);
    ReadOnlySpan<byte> payload = archive.AsSpan(payloadOffset);

    if (originalLength > 0 && payload.IsEmpty)
      throw new InvalidDataException("Archive contains no payload");

    _tree.BuildFromFrequencies(frequencies);
    _data = _tree.Decode(payload, (int)originalLength);
  }

  private static byte[] BuildArchive(ReadOnlySpan<byte> contents, HuffmanTree tree)
  {
    byte[] payload = tree.EncodeToBytes(contents);
    int[] frequencies = tree.GetFrequencies();

    using var stream = new MemoryStream();
    using (var writer = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true))
    {
      writer.Write(Magic);
      writer.Write(FormatVersion);
      writer.Write((long)contents.Length);
      foreach (int frequency in frequencies)
        writer.Write(frequency);
      writer.Write(payload);
    }

    return stream.ToArray();
  }
}
