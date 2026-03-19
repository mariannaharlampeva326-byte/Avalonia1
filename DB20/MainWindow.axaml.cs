using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using DB20.Views;
using DB20.Models;

namespace DB20;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        App.MainWindow=this;
        App.MainWindow.MainContentControl.Content=new AuthUC();
    }
}