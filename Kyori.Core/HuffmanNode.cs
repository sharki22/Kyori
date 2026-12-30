namespace Kyori.Core;


public class HuffmanNode
{
  public byte Symbol { get; init; }
  public int Frequency { get; init; }
  public HuffmanNode? Left { get; init; }
  public HuffmanNode? Right { get; init; }

  public bool IsLeaf => Left == null && Right == null;
}
