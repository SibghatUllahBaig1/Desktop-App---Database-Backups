using Avalonia.Controls;
using DatabaseBackupApp.ViewModels;

namespace DatabaseBackupApp.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            var viewModel = new MainWindowViewModel();
            viewModel.SetParentWindow(this);
            DataContext = viewModel;
        }
    }
}
