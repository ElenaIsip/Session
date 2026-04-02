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
using Zachet.AppDate;

namespace Zachet.PagesP
{
    /// <summary>
    /// Логика взаимодействия для ResponsiblePage.xaml
    /// </summary>
    public partial class ResponsiblePage : Page
    {
        public ResponsiblePage()
        {
            InitializeComponent();
             ResDG.ItemsSource = Connect.econtext.Responsible.ToList();
        }

        private void Editbtn_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditPage((sender as Button).DataContext as Responsible));
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditPage(null));
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var delRes = ResDG.SelectedItems.Cast<Responsible>().ToList();
            if (MessageBox.Show($"Удалить{delRes.Count} запись", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                Connect.econtext.Responsible.RemoveRange(delRes);
            try
            {
                Connect.econtext.SaveChanges();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            ResDG.ItemsSource = Connect.econtext.Responsible.ToList();
        }
    }
}
