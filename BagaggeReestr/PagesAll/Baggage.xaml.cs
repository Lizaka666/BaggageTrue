using BagaggeReestr.AppConnect;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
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

namespace BagaggeReestr.PagesAll
{
    /// <summary>
    /// Логика взаимодействия для Baggage.xaml
    /// </summary>
    public partial class Baggage : Page
    {
        public Baggage()
        {
            InitializeComponent();
            InitializePage();
            this.IsVisibleChanged += (s, e) =>
            {
                if (this.IsVisible)
                {
                    // Как только вернулись на страницу — обновляем список
                    LoadBaggage();
                }
            };
        }
        private void InitializePage()
        {
            try
            {
                // 📚 Загрузка рецептов из базы данных
                LoadBaggage();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Сбой при загрузке страницы: " + ex.Message, "Ошибка!",  MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void LoadBaggage()
        {
            // Фильтруем список по полю owner_id
            var suitcase = ClassAppConnect.model01.suitcase
                                          .Where(x => x.owner_id == AppConnect.ClassAppConnect.CurrentUser.id)
                                          .ToList();

            // Устанавливаем источник данных
            listBaggage.ItemsSource = suitcase;
        }
        private void Button_Click(object sender, RoutedEventArgs e)//новый багаж
        {
            NavigationService.Navigate(new AddBaggage());
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)//отследить
        {
            var selected = (sender as Button).DataContext as suitcase;
            NavigationService.Navigate(new BaggageStatusPage(selected, 1));
        }
        private void btnTreck_Click(object sender, RoutedEventArgs e)
        {
            var selected = (sender as Button).DataContext as suitcase;
            NavigationService.Navigate(new BaggageStatusPage(selected, 0));
        }
    }
}
