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
using Pract12.Model;
using Pract12.Service;

namespace Pract12.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public StudentsService service { get; set; } = new StudentsService();
        public User user { get; set; } = new User();

        private void MainPage_Loaded(object sender, RoutedEventArgs e)
        {
            service.GetAll();
        }
        public MainPage()
        {
            InitializeComponent();
            Loaded += MainPage_Loaded;
        }

   
        private void Add(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new StudentFormPage());
        }

        private void Delete(object sender, RoutedEventArgs e)
        {
            if (user == null)
            {
                MessageBox.Show("Выберите элемент");
                return;
            }
            
                service.Remove(user);
            
        }
        public void Edit(object sender, RoutedEventArgs e)
        {
            if (user == null)
            {
                MessageBox.Show("Выберите элемент");
                return;
            }
            NavigationService.Navigate(new StudentFormPage(user));
        }
    }
}
