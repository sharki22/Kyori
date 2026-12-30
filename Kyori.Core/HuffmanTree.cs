using System.Text;

namespace Kyori.Core;



public class HuffmanTree
{
  private HuffmanNode? _root;
  private const int ABCSize = 256;

  private readonly string?[] _codes = new string?[ABCSize];


  public void Build(ReadOnlySpan<byte> data)
  {
    Array.Clear(_codes);
    _root = null;
    if (data.IsEmpty)
      return;

    int[] frequences = new int[ABCSize];

    foreach (var b in data)
    {
      frequences[b]++;
    }

    var queue = new PriorityQueue<HuffmanNode, (int Freq, int Order)>();
    int order = 0;
    for (int i = 0; i < ABCSize; i++)
    {
      if (frequences[i] > 0)
      {
        queue.Enqueue(
            new HuffmanNode { Symbol = (byte)i, Frequency = frequences[i] },
            (frequences[i], order++)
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
