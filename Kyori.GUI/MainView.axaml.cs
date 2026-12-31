using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;

namespace Kyori.GUI;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
    }
    private async  void BrowseButton_Click(object? sender,  RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel is null) return;

        // Открываем диалог выбора файла
        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Выберите файл для обработки",
            AllowMultiple = false
        });

        // Если файл выбран, передаем локальный путь во ViewModel
        if (files.Count >= 1 && DataContext is MainViewModel vm)
        {
            vm.FilePath = files[0].Path.LocalPath;
        }
    }
}