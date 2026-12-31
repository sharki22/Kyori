using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace Kyori.GUI;

public partial class App : Application
{
  public override void Initialize()
  {
    AvaloniaXamlLoader.Load(this);
  }

  public override void OnFrameworkInitializationCompleted()
  {
    if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
    {
      var window = new Window
      {
        Title = "Kyori",
        Width = 520,
        Height = 260,
        Content = new MainView(),
        DataContext = new MainViewModel()
      };
      desktop.MainWindow = window;
    }

    base.OnFrameworkInitializationCompleted();
  }
}
