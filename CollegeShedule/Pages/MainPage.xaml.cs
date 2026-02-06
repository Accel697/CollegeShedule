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
using CollegeShedule.Database;

namespace CollegeShedule.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (var context = new collegeEntities())
            {
                var groups = context.StudyGroup.ToList();
                LVGroups.ItemsSource = null;
                LVGroups.ItemsSource = groups;
            }
        }

        private void LVGroups_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (LVGroups.SelectedItem is StudyGroup selectedGroup)
            {
                if (selectedGroup != null) NavigationService.Navigate(new GroupShedulePage(selectedGroup));
            }
        }
    }
}
