using BagaggeReestr.AppConnect;
using Microsoft.Win32;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace BagaggeReestr.PagesAll
{
    public partial class AddBaggage : Page
    {
        public AddBaggage()
        {
            InitializeComponent();
        }
        private string _selectedImagePath = "";
        private void btnSelectPhoto_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Image files (*.jpg, *.png) | *.jpg; *.png";

            if (openFile.ShowDialog() == true)
            {
                _selectedImagePath = openFile.FileName;
                // Отображаем выбранную картинку в Image
                imgBaggage.Source = new BitmapImage(new Uri(_selectedImagePath));
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            string errors = "";

            if (string.IsNullOrWhiteSpace(tbModel.Text))
                errors += "Введите модель чемодана\n";

            if (string.IsNullOrWhiteSpace(tbColor.Text))
                errors += "Укажите цвет\n";

            if (string.IsNullOrWhiteSpace(tbMaterial.Text))
                errors += "Укажите материал\n";

            // Проверка веса: должен быть числом и больше 0
            if (!decimal.TryParse(tbWeight.Text, out decimal weightValue) || weightValue <= 0)
                errors += "Введите корректный вес (больше 0)\n";

            // 2. Если есть ошибки — показываем их и прерываем выполнение
            if (errors != "")
            {
                MessageBox.Show(errors, "Внимание!", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 3. Если дошли сюда — данные в порядке, сохраняем
            try
            {
                suitcase newSuit = new suitcase()
                {
                    qr_code = "QR-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                    owner_id = ClassAppConnect.CurrentUser.id,
                    model = tbModel.Text,
                    color = tbColor.Text,
                    material = tbMaterial.Text,
                    weight = weightValue, // Используем уже проверенное число

                    photo = _selectedImagePath,

                    status = "Registered",
                    registration_date = DateTime.Now,
                    is_aggressive = cbAggressive.IsChecked,
                    has_magic_background = cbMagic.IsChecked,
                    is_escaping = cbEscaping.IsChecked
                };

                ClassAppConnect.model01.suitcase.Add(newSuit);
                ClassAppConnect.model01.SaveChanges();

                MessageBox.Show("Чемодан успешно зарегистрирован!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                // Если база все равно ругнется, выведем подробности
                MessageBox.Show("Ошибка сохранения в базу: " + ex.Message);
            }

        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}