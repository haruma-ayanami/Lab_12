using Lab_12.ViewModels;
using System.Windows;

namespace Lab_12;

public partial class MainWindow : Window
{
    public MainWindow(ContactsListViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}