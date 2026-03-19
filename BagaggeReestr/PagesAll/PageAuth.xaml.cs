using BagaggeReestr.AppConnect;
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

namespace BagaggeReestr.PagesAll
{
    /// <summary>
    /// Логика взаимодействия для PageAuth.xaml
    /// </summary>
    public partial class PageAuth : Page
    {
        public PageAuth()
        {
            InitializeComponent();
        }

        private void Auth_click(object sender, RoutedEventArgs e)
        {
            string CurrentRole = "Passenger";
            if (Logistician.IsChecked == true)
            {
                CurrentRole = "Logistican";
            }
            else if(Passenger.IsChecked == true)
            {
                CurrentRole = "Passenger";
            }
            else if (Inspector.IsChecked == true)
            {
                CurrentRole = "Inspector";
            }
            var userCheckRole = ClassAppConnect.model01.users.FirstOrDefault(x => CurrentRole == x.role);
            if (userCheckRole == null) MessageBox.Show("Такого пользователя нет", "Ошибка авторизации",         //ПРОВЕРКА РОЛИ ДОДЕЛАТЬ ВЫВОД ТИПО У ВАС НЕТ КАБИНЕТА
                            MessageBoxButton.OK, MessageBoxImage.Error);


            if (userCheckRole.role == "Passenger")
            {
                try
                {

                    var userObj = ClassAppConnect.model01.users.FirstOrDefault(x => x.full_name == Login.Text && x.ticket_number == BiletNum.Text && CurrentRole == x.role);
                    if (userObj == null)
                    {
                        MessageBox.Show("Такого пользователя нет", "Ошибка авторизации",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    else
                    {
                        MessageBox.Show("Здравствуйте, Пассажир " + userObj.full_name + "!\n" + "Номер вашего билета: " + userObj.ticket_number,
                            "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                        ClassAppConnect.MainFrame.Navigate(new Baggage());//главная страница
                    }
                }
                catch (Exception ex)
                {

                    MessageBox.Show("Ошибки" + ex.Message.ToString(), "Критическая ошибка приложения", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }

            else if (Logistician.IsChecked == true || Inspector.IsChecked == true)
            {
                MessageBox.Show("Для вашей роли нет кабинета!", "Ошибка авторизации",
                            MessageBoxButton.OK, MessageBoxImage.Error);
            }
            }

        private void ButonReg_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("В разработке.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Passenger_Checked(object sender, RoutedEventArgs e)
        {

        }
    }
}
