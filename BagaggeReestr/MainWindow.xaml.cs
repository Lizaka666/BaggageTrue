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

namespace BagaggeReestr
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            AppConnect.ClassAppConnect.model01 = new AppConnect.baggage_portal_systemEntities();
            AppConnect.ClassAppConnect.MainFrame = CoolFrame;
            CoolFrame.Navigate(new PagesAll.PageAuth());
        }

        private void Frame_Navigated(object sender, NavigationEventArgs e)
        {

        }
    }
}
