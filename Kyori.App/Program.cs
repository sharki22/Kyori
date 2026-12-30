using Kyori.Core;

namespace Kyori.App;


internal class Program
{

  static void Main()
  {
    var Kyori = new Archiver();
    var input = "../Kyori.App/Program.cs";
    var output = "./Encoded.sakura";
    Kyori.Encode(input, output);

    Kyori.Decode(output);
  }

}
