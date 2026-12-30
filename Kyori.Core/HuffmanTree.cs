using System.Text;

namespace Kyori.Core;



public class HuffmanTree
{
  private HuffmanNode? _root;
  private const int ABCSize = 256;

  private readonly string?[] _codes = new string?[ABCSize];
  private readonly int[] _frequencies = new int[ABCSize];


  public void Build(ReadOnlySpan<byte> data)
  {
    Array.Clear(_codes);
    Array.Clear(_frequencies);
    _root = null;
    if (data.IsEmpty)
      return;

    foreach (var b in data)
    {
      _frequencies[b]++;
    }

    BuildTree();
  }

  public void BuildFromFrequencies(ReadOnlySpan<int> frequencies)
  {
    if (frequencies.Length != ABCSize)
      throw new ArgumentException($"Expected {ABCSize} frequencies", nameof(frequencies));

    Array.Clear(_codes);
    Array.Clear(_frequencies);
    _root = null;

    long total = 0;
    for (int i = 0; i < ABCSize; i++)
    {
      if (frequencies[i] < 0)
        throw new ArgumentException("Frequencies must not be negative", nameof(frequencies));
      _frequencies[i] = frequencies[i];
      total += frequencies[i];
    }

    if (total == 0)
      return;

    BuildTree();
  }

  public int[] GetFrequencies() => (int[])_frequencies.Clone();

  private void BuildTree()
  {
    var queue = new PriorityQueue<HuffmanNode, (int Freq, int Order)>();
    int order = 0;
    for (int i = 0; i < ABCSize; i++)
    {
      if (_frequencies[i] > 0)
      {
        queue.Enqueue(
            new HuffmanNode { Symbol = (byte)i, Frequency = _frequencies[i] },
            (_frequencies[i], order++)
            );
      }

    }
    while (queue.Count > 1)
    {
      var left = queue.Dequeue();
      var right = queue.Dequeue();

      var parent = new HuffmanNode
      {
        Frequency = left.Frequency + right.Frequency,
        Left = left,
        Right = right
      };
      queue.Enqueue(parent, (parent.Frequency, order++));

    }

    _root = queue.Dequeue();

    if (_root.IsLeaf)
    {
      _codes[_root.Symbol] = "0";

    }
    else
    {
      BuildCodes(_root, "");
    }
  }

  public string Encode(ReadOnlySpan<byte> data)
  {
    var str = new StringBuilder();
    foreach (byte b in data)
    {
      str.Append(_codes[b]);

    }
    return str.ToString();
  }

  public byte[] EncodeToBytes(ReadOnlySpan<byte> data)
  {
    long totalBits = 0;
    foreach (byte b in data)
    {
      string? code = _codes[b];
      if (code == null)
        throw new InvalidOperationException($"No Huffman code for byte {b}");
      totalBits += code.Length;
    }

    if (totalBits > int.MaxValue)
      throw new InvalidOperationException("Input is too large to encode");

    var result = new byte[(totalBits + 7) / 8];
    int bitPos = 0;

    foreach (byte b in data)
    {
      foreach (char c in _codes[b]!)
      {
        if (c == '1')
          result[bitPos >> 3] |= (byte)(1 << (7 - (bitPos & 7)));
        bitPos++;
      }
    }

    return result;
  }

  public byte[] Decode(string encodedBits)
  {
    if (_root == null || string.IsNullOrEmpty(encodedBits))
      return [];

    if (_root.IsLeaf)
    {
      var singleResult = new byte[encodedBits.Length];
      Array.Fill(singleResult, _root.Symbol);
      return singleResult;
    }
    var result = new List<byte>();
    var current = _root;

    foreach (var c in encodedBits)
    {
      current = c == '0' ? current!.Left : current!.Right;

      if (current!.IsLeaf)
      {
        result.Add(current.Symbol);
        current = _root;

      }
    }
    return [.. result];

  }

  public byte[] Decode(ReadOnlySpan<byte> packed, int originalLength)
  {
    if (originalLength == 0)
      return [];
    if (originalLength < 0)
      throw new ArgumentOutOfRangeException(nameof(originalLength));
    if (_root == null)
      throw new InvalidDataException("Huffman tree is not built");

    if (_root.IsLeaf)
    {
      int requiredBytes = (originalLength + 7) / 8;
      if (packed.Length < requiredBytes)
        throw new InvalidDataException("Archive is truncated or corrupted");

      var singleResult = new byte[originalLength];
      Array.Fill(singleResult, _root.Symbol);
      return singleResult;
    }

    var result = new byte[originalLength];
    int produced = 0;
    var current = _root;
    int totalBits = packed.Length * 8;

    for (int bitPos = 0; bitPos < totalBits && produced < originalLength; bitPos++)
    {
      bool one = (packed[bitPos >> 3] & (1 << (7 - (bitPos & 7)))) != 0;
      current = one ? current!.Right : current!.Left;
      if (current == null)
        throw new InvalidDataException("Archive contains an invalid code");

      if (current.IsLeaf)
      {
        result[produced++] = current.Symbol;
        current = _root;
      }
    }

    if (produced != originalLength)
      throw new InvalidDataException("Archive is truncated or corrupted");

    return result;
  }

  private void BuildCodes(HuffmanNode? node, string prefix)
  {
    if (node == null) return;
    if (node.IsLeaf)
    {
      _codes[node.Symbol] = prefix;
      return;
    }
    BuildCodes(node.Left, prefix + "0");
    BuildCodes(node.Right, prefix + "1");
  }
}
