using _23._106_dem_25.Pages;
using System.Windows;

namespace _23._106_dem_25
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            IFrame.NavigationService.Navigate(new Auth());
        }
    }
}
