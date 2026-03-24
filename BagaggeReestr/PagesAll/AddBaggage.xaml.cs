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
            try
            {
                suitcase newSuit = new suitcase()
                {
                    qr_code = "QR-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                    owner_id = ClassAppConnect.CurrentUser.id,
                    model = tbModel.Text,
                    color = tbColor.Text,
                    material = tbMaterial.Text,
                    weight = decimal.TryParse(tbWeight.Text, out decimal w) ? w : 0,

                    // Сохраняем путь к фото (или само фото, если база поддерживает)
                    photo = _selectedImagePath,

                    status = "Registered",
                    registration_date = DateTime.Now,
                    is_aggressive = cbAggressive.IsChecked,
                    has_magic_background = cbMagic.IsChecked,
                    is_escaping = cbEscaping.IsChecked
                };

                ClassAppConnect.model01.suitcase.Add(newSuit);
                ClassAppConnect.model01.SaveChanges();

                MessageBox.Show("Данные сохранены!");
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}