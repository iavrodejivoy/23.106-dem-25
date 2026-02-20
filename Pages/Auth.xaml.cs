using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using _23._106_dem_25.Model;

namespace _23._106_dem_25.Pages
{
    /// <summary>
    /// Логика взаимодействия для Auth.xaml
    /// </summary>
    public partial class Auth : Page
    {
        public Auth()
        {
            InitializeComponent();
        }

        private void Benter_Click(object sender, RoutedEventArgs e)
        {
            string Ulogin = Tlogin.Text;
            string Upass = Tpass.Text;

            try
            {
                var user = demekzEntities.GetContext().Users.FirstOrDefault(x => x.login == Ulogin && x.password == Upass);

                if (user != null)
                    NavigationService.Navigate(new Pprods());
                else
                    MessageBox.Show("Неверно введен логин или пароль");
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Ошибка" +  ex.Message);
            }
        }
    }
}
