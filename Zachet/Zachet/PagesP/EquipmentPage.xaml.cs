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
    /// Логика взаимодействия для EquipmentPage.xaml
    /// </summary>
    public partial class EquipmentPage : Page
    {
        public EquipmentPage()
        {
            InitializeComponent();

        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // Загружаем данные в DataGrid
            var equipment = Connect.econtext.Equipment.ToList();
            EquipmentDG.ItemsSource = equipment;

            // Заполняем ComboBox для фильтрации
            var filterNames = equipment.Select(s => s.Name).Distinct().ToList();
            filterNames.Insert(0, "По умолчанию");
            FilterP.ItemsSource = filterNames;
            FilterP.SelectedIndex = 0; // Устанавливаем "По умолчанию"

            var sortOptions = new List<string>
            {
                "Без сортировки",
                "По возрастанию (1-9)",
                "По убыванию (9-1)"
            };
            Refr.ItemsSource = sortOptions;
            Refr.SelectedIndex = 0;
        }

       
        private void FilterP_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpDate();
        }

        void UpDate()
        {
            var allEquipment = Connect.econtext.Equipment.ToList();
            var result = allEquipment;

            // 1. Применяем фильтрацию по названию
            if (FilterP.SelectedIndex > 0 && FilterP.SelectedItem != null)
            {
                string selectedName = FilterP.SelectedItem.ToString();
                result = result.Where(s => s.Name == selectedName).ToList();
            }

            // 2. Применяем сортировку по количеству
            if (Refr.SelectedIndex > 0 && Refr.SelectedItem != null)
            {
                string sortOption = Refr.SelectedItem.ToString();

                if (sortOption == "По возрастанию (1-9)")
                {
                    result = result.OrderBy(s => s.Count).ToList();
                }
                else if (sortOption == "По убыванию (9-1)")
                {
                    result = result.OrderByDescending(s => s.Count).ToList();
                }
            }

            // Обновляем DataGrid
            EquipmentDG.ItemsSource = result;

        }

        private void Refr_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpDate();
        }
    }
}
