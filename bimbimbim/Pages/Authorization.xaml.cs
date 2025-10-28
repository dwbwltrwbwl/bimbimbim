using bimbimbim.ApplicationData;
using bimbimbim.Statics;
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

namespace bimbimbim.Pages
{
    /// <summary>
    /// Логика взаимодействия для Authorization.xaml
    /// </summary>
    public partial class Authorization : Page
    {
        public Authorization()
        {
            InitializeComponent();
        }

        private void ButtonLogIn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var userObj = AppConnect.model01.users.FirstOrDefault(x => x.login == TBLogin.Text && x.password == PBPassword.Password);
                if (userObj == null)
                {
                    MessageBox.Show("Такого пользователя нет!", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    AppConnect.CurrentUserId = userObj.idUser;
                    switch (userObj.idRole)
                    {
                        case 1:
                            MessageBox.Show("Здравствуйте, Администратор " + userObj.fio + "!", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                            CurrentSession.CurrentUser = userObj;
                            NavigationService.Navigate(new Pages.DataOutput());
                            break;
                        case 2:
                            MessageBox.Show("Здравствуйте, Менеджер " + userObj.fio + "!", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                            CurrentSession.CurrentUser = userObj;
                            NavigationService.Navigate(new Pages.DataOutput());
                            break;
                        case 3:
                            MessageBox.Show("Здравствуйте, Авторизированный клиент " + userObj.fio + "!", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                            CurrentSession.CurrentUser = userObj;
                            NavigationService.Navigate(new Pages.DataOutput());
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message.ToString(), "Уведомление", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        private void Hyperlink_Click(object sender, RoutedEventArgs e)
        {
            AppConnect.CurrentUserId = 0;
            NavigationService.Navigate(new Pages.DataOutput());
        }
    }
}
