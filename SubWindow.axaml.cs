using Avalonia.Controls;
using Avalonia.Interactivity;

namespace test_avalonia;

public partial class SubWindow : Window
{
  public SubWindow()
  {
    InitializeComponent();
  }

  private void Close_sub_onClick(object? sender, RoutedEventArgs e)
  {
    var mainWindow = new MainWindow();
    Close();
    mainWindow.Show();
  }
}