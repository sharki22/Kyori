using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kyori.Core;

namespace Kyori.GUI;

public partial class MainViewModel : ObservableObject
{
  [ObservableProperty]
  [NotifyCanExecuteChangedFor(nameof(EncodeCommand))]
  [NotifyCanExecuteChangedFor(nameof(DecodeCommand))]
  private string _filePath = string.Empty;

  [ObservableProperty]
  private string _statusMessage = "Ожидание выбора файла...";

  // Проверка: кнопки активны только если файл существует
  private bool CanExecuteFileAction() => !string.IsNullOrWhiteSpace(FilePath) && File.Exists(FilePath);

  [RelayCommand(CanExecute = nameof(CanExecuteFileAction))]
  private async Task EncodeAsync()
  {
    StatusMessage = "Кодирование...";
    var archiver = new Archiver();
    archiver.Encode(FilePath);
    string outPath = FilePath + ".sakura";
    archiver.SaveToFile(outPath);
    StatusMessage = $"Успешно закодировано в: {outPath}";
  }

  [RelayCommand(CanExecute = nameof(CanExecuteFileAction))]
  private async Task DecodeAsync()
  {
    StatusMessage = "Декодирование...";
    var archiver = new Archiver();
    archiver.Decode(FilePath);
    string outPath = FilePath.EndsWith(".sakura", StringComparison.OrdinalIgnoreCase)
      ? FilePath[..^".sakura".Length]
      : FilePath + ".decoded";

    archiver.SaveToFile(outPath);

    StatusMessage = $"Успешно декодировано в: {outPath}";
  }
}
