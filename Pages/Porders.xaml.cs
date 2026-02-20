using _23._106_dem_25.Model;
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

namespace _23._106_dem_25.Pages
{
    /// <summary>
    /// Логика взаимодействия для Porders.xaml
    /// </summary>
    public partial class Porders : Page
    {
        private List<Orders> Lords;
        public Porders()
        {
            InitializeComponent();
            Lords = demekzEntities.GetContext().Orders.ToList();
            DGprod.ItemsSource = Lords;
        }

        private void Bprods_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Pprods());
        }

        private void Bpvz_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Ppvz());
        }
    }
}
