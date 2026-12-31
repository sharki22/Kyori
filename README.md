# Kyori is a simple Huffman tree archiver

I used my old variant of this archiver written in C++ and rewrite it in C# because i wanted to practice with C# more.

Basically this archiver has such features as
1. archive files  with compression
2. unzip archived files

This two features works with either TUI interface or with GUI on Avalonia.


I also make a 3 projects under 1 solution as i didnt like my C++ architecture. Well, The Core is the one responsible for encoding and decoding information. App is a TUI  and GUI is...well GUI.

# To run this archiver u have two ways:
1. as a TUI dotnet run --project /Kyori.App
2. and a GUI dotnet run --project /Kyori.GUI
