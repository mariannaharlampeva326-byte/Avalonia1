using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Interactivity;
using System.Linq;
using DB20.Entities;
using DB20.Models;



namespace DB20.Views;

public partial class AuthUC : UserControl
{
    public AuthUC()
    {
        InitializeComponent();
        LoginButton.Click += LoginButton_OnClick;
    }
    public void LoginButton_OnClick(object? sender, RoutedEventArgs e)
    {
        var loginUser = Context.Connect.Users
            .FirstOrDefault(x => x.Login == LoginTextBox.Text &&
                         x.Password == PasswordTextBox.Text);

        if(loginUser != null)
        {
            App.MainWindow.MainContentControl.Content = new MainUC();
        }
    }
}