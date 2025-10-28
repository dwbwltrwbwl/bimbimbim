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
        public DataOutput()
        {
            InitializeComponent();
            allTovaries = AppConnect.model01.tovary.ToList();

            listTovaries.ItemsSource = allTovaries;
        }
        public DataOutput(users user)
        {
            InitializeComponent();
            allTovaries = AppConnect.model01.tovary.ToList();

            listTovaries.ItemsSource = allTovaries;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            
        }

    }
}
