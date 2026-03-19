using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using DB20.Entities;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using DB20.Models;

namespace DB20.Views;

public partial class MainUC : UserControl
{
    public List<Product> ProductList{get; set;} = new List<Product>();
    public MainUC()
    {
        InitializeComponent();
        ProductList = Context.Connect.Products.Include(c=> c.ManufacturerNavigation)
        .Include(c=> c.Namesproduct)
        .Include(c=> c.Orderproducts)
        .Include(c=> c.SupplierNavigation).ToList();

        MUControl.Loaded += Control_OnLoaded;
       ProductListBox.SelectionChanged += ProductListBox_OnSelectionChanged;
    }
    public void Control_OnLoaded(object? sender, RoutedEventArgs e)
    {
        DataContext = this;
    }
     private void AddButton_OnClick(object? sender, RoutedEventArgs e)
    {
        App.MainWindow.MainContentControl.Content = new EditAddProductUC();
    }
    Product selectProducts;

    private void ProductListBox_OnSelectionChanged(object? sender, RoutedEventArgs e)
    {
        selectProducts=(Product)ProductListBox.SelectedItem; 
    }
    private void EditButton_OnClick(object? sender, RoutedEventArgs e)
    {
        App.MainWindow.MainContentControl.Content=new EditAddProductUC(selectProducts);
    }
    private void DeleteButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (Context.Connect.Orderproducts.FirstOrDefault(c => c.ProductNavigation.Article == selectProducts.Article) != null)
        {
            
        }
        else
        {
            Context.Connect.Products.Remove(selectProducts);
            Context.Connect.SaveChanges();
        }
           App.MainWindow.MainContentControl.Content = new MainUC();
    }
}
