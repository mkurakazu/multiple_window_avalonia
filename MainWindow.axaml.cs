using Avalonia.Controls;
using Avalonia.Interactivity;

namespace test_avalonia;

public partial class MainWindow : Window
{
  public MainWindow()
  {
    InitializeComponent();
  }

  private void Start_onClick(object? sender, RoutedEventArgs e)
  {
    System.Console.WriteLine("Click!");
  }

  private void Exit_onClick(object? sender, RoutedEventArgs e)
  {
    Close();
  }

  private void Open_sub_onClick(object? sender, RoutedEventArgs e)
    {
      var subWindow = new SubWindow();
      Hide();
      subWindow.Show();
    }
}