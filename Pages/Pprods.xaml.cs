using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using _23._106_dem_25.Model;

namespace _23._106_dem_25.Pages
{
    /// <summary>
    /// Логика взаимодействия для Pprods.xaml
    /// </summary>
    public partial class Pprods : Page
    {
        private List<Products> Lprods;
        public Pprods()
        {
            InitializeComponent();
            Lprods = demekzEntities.GetContext().Products.ToList();
            DGprod.ItemsSource = Lprods;
        }

        private void Bpvz_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Ppvz());
        }

        private void Borders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Porders());
        }
    }
}
