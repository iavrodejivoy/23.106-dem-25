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
    /// Логика взаимодействия для Ppvz.xaml
    /// </summary>
    public partial class Ppvz : Page
    {
        private List<PVZ> Lpvz;
        public Ppvz()
        {
            InitializeComponent();
            Lpvz = demekzEntities.GetContext().PVZ.ToList();
            DGpvz.ItemsSource = Lpvz;
        }

        private void Bprods_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Pprods());
        }

        private void Borders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Porders());
        }
    }
}
