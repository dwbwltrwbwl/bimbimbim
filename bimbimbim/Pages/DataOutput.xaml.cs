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
    /// Логика взаимодействия для DataOutput.xaml
    /// </summary>
    public partial class DataOutput : Page
    {
        private List<tovary> allTovaries;
        public DataOutput()
        {
            InitializeComponent();
            LoadProducts();
        }
        public DataOutput(users user)
        {
            InitializeComponent();
            LoadProducts();
        }
        private void LoadProducts()
        {
            ProductList.ItemsSource = AppConnect.model01.tovary.ToList();
        }
        private void LogOutButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentSession.CurrentUser = null;
            NavigationService.GoBack();
        }
    }
}
