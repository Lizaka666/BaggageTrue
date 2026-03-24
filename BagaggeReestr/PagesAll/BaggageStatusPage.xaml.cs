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
    /// Логика взаимодействия для BaggageStatusPage.xaml
    /// </summary>
    public partial class BaggageStatusPage : Page
    {
            private suitcase _currentSuitcase;
            private int _viewMode; // 0 - Трекинг, 1 - Инциденты

            // Конструктор принимает объект чемодана и режим отображения
            public BaggageStatusPage(suitcase selected, int mode)
            {
                InitializeComponent();
                _currentSuitcase = selected;
                _viewMode = mode;

                LoadData();
            }

            private void LoadData()
            {
                try
                {
                    if (_viewMode == 0)
                    {
                        txtTitle.Text = $"Трекинг: {_currentSuitcase.model}";
                        LoadTracking();
                    }
                    else
                    {
                        txtTitle.Text = $"Инциденты: {_currentSuitcase.model}";
                        LoadIncidents();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при получении данных: " + ex.Message);
                }
            }

            private void LoadTracking()
            {
                // Берем данные из таблицы tracking и фильтруем по ID чемодана
                var trackingData = ClassAppConnect.model01.tracking
                    .Where(x => x.suitcase_id == _currentSuitcase.id)
                    .OrderByDescending(x => x.time) // Новые события сверху
                    .ToList()
                    .Select(x => new
                    {
                        DisplayInfo = $"{x.time:HH:mm} — {x.status}",
                        SubInfo = $"Локация: {x.coordinate}"
                    }).ToList();

                listStatus.ItemsSource = trackingData;

                if (trackingData.Count == 0)
                {
                    MessageBox.Show("История перемещений не найдена.", "Оповещение", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }

            private void LoadIncidents()
            {
                // Берем данные из таблицы incident
                var incidentData = ClassAppConnect.model01.incident
                    .Where(x => x.suitcase_id == _currentSuitcase.id)
                    .OrderByDescending(x => x.date)
                    .ToList()
                    .Select(x => new
                    {
                        DisplayInfo = $"{x.date:dd.MM.yyyy} — {x.type}",
                        SubInfo = $"Описание: {x.description}\nСтатус: {x.status} | Ущерб: {x.damage_amount} руб."
                    }).ToList();

                listStatus.ItemsSource = incidentData;

                if (incidentData.Count == 0)
                {
                    MessageBox.Show("Инцидентов с данным чемоданом не зафиксировано.", "Оповещение", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }

            private void Back_Click(object sender, RoutedEventArgs e)
            {
                NavigationService.GoBack();
            }
    }
}
