using bimbimbim.ApplicationData;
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
    /// Логика взаимодействия для DataOutput.xaml
    /// </summary>
    public partial class DataOutput : Page
    {
        private List<tovary> allTovaries;
        private List<tovary> filteredTovaries;
        private int currentUserRole;
        public DataOutput()
        {
            InitializeComponent();
            currentUserRole = GetCurrentUserRole();
            allTovaries = AppConnect.model01.tovary.ToList();

            foreach (var tovar in allTovaries)
            {
                tovar.BackgroundColor = tovar.discount > 15 ? "#2E8B57" : "Transparent";
            }

            listTovaries.ItemsSource = allTovaries;
            UpdateInterfaceVisibility();
        }
        private int GetCurrentUserRole()
        {
            try
            {
                if (AppConnect.CurrentUserId > 0)
                {
                    var currentUser = AppConnect.model01.users.Find(AppConnect.CurrentUserId);
                    if (currentUser != null && currentUser.id_role.HasValue)
                    {
                        return currentUser.id_role.Value;
                    }
                }
                return 3;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при получении роли пользователя: {ex.Message}");
                return 3;
            }
        }

        private void UpdateInterfaceVisibility()
        {
            int userRole = GetCurrentUserRole();
            bool isAdmin = userRole == 1;
            bool isManager = userRole == 2;
            bool canSeeSearchAndFilter = isAdmin || isManager;
            AddButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            DeleteButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            TextSearch.Visibility = canSeeSearchAndFilter ? Visibility.Visible : Visibility.Collapsed;
            ComboSort.Visibility = canSeeSearchAndFilter ? Visibility.Visible : Visibility.Collapsed;
            ComboFilter.Visibility = canSeeSearchAndFilter ? Visibility.Visible : Visibility.Collapsed;
        }
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (listTovaries.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите запись для удаления",
                                "Внимание",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            var confirmResult = MessageBox.Show("Вы уверены, что хотите удалить товар?",
                                                "Подтверждение удаления",
                                                MessageBoxButton.YesNo,
                                                MessageBoxImage.Question);
            if (confirmResult != MessageBoxResult.Yes)
                return;

            try
            {
                var selectedTovar = (tovary)listTovaries.SelectedItem;
                int tovarId = selectedTovar.id_tovar;
                var productToDelete = AppConnect.model01.tovary
                    .FirstOrDefault(p => p.id_tovar == tovarId);

                if (productToDelete != null)
                {
                    var relatedOrders = AppConnect.model01.zakazy
                        .Where(z => z.id_tovar == tovarId)
                        .ToList();

                    if (relatedOrders.Any())
                    {
                        MessageBox.Show("Невозможно удалить товар, так как он присутствует в заказах.\n" +
                                       "Сначала удалите связанные заказы.",
                                        "Ошибка удаления",
                                        MessageBoxButton.OK,
                                        MessageBoxImage.Error);
                        return;
                    }

                    AppConnect.model01.tovary.Remove(productToDelete);
                    AppConnect.model01.SaveChanges();
                    allTovaries.Remove(selectedTovar);
                    listTovaries.ItemsSource = null;
                    listTovaries.ItemsSource = allTovaries;

                    MessageBox.Show("Продукт успешно удален!",
                                    "Успех",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}\n\n" +
                               "Подробности: " + ex.InnerException?.Message,
                                "Ошибка базы данных",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

    }
}
