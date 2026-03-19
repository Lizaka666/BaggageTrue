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
            // Получаем все рецепты из базы данных
            var suitcase = ClassAppConnect.model01.suitcase.ToList();

            // Устанавливаем источник данных для ListView
            listBaggage.ItemsSource = suitcase;
        }
        private void Button_Click(object sender, RoutedEventArgs e)//новый багаж
        {
            NavigationService.Navigate(new AddBaggage());
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)//отследить
        {

        }

        private void btnTreck_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
