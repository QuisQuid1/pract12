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
    /// Логика взаимодействия для StudentFormPage.xaml
    /// </summary>
    public partial class StudentFormPage : Page
    {
        private StudentsService _service = new StudentsService();

        public User _user = new User();
        bool isEdit = false;

        public StudentFormPage(User editUser = null)
        {
            InitializeComponent();

            if (editUser != null)
            {
                _user = editUser;
                isEdit = true;
            }
            else
            {
                _user.CreatedAt = DateTime.Today;
            }

            DataContext = _user;
        }


        private void save(object sender, RoutedEventArgs e)
        {
            if (isEdit)
                _service.Commit();
            else
                _service.Add(_user);

            NavigationService.GoBack();
        }

        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void EmailTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
