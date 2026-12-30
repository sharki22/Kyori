using System.Text;
using Kyori.Core;

namespace Kyori.App;


internal class Program
{

  static void Main(string[] args)
  {
    ArgumentNullException.ThrowIfNull(args);

    var input = args[0];
    var original = Encoding.UTF8.GetBytes(input);
    var tree = new HuffmanTree();

    tree.Build(original);


    var bits = tree.Encode(original);
    Console.WriteLine(bits);


    var restored = tree.Decode(bits);
    Console.WriteLine(restored.SequenceEqual(original));
    Console.WriteLine(Encoding.UTF8.GetString(restored));
  }

}
