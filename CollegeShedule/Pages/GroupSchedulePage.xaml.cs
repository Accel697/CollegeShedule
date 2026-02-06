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
    /// Логика взаимодействия для GroupShedulePage.xaml
    /// </summary>
    public partial class GroupShedulePage : Page
    {
        StudyGroup _group = new StudyGroup();

        public GroupShedulePage(StudyGroup group)
        {
            InitializeComponent();
            _group = group;
            DataContext = _group;
            LoadData();
        }

        private void LoadData()
        {
            using (var context = new collegeEntities())
            {
                var groupSchedule = context.Schedule.Include("DayOfWeek").Include("Discipline").Include("Couple").Include("Teacher").Include("Classroom").Where(s => s.group_id == _group.id).ToList();
                LVCouples.ItemsSource = null;
                LVCouples.ItemsSource = groupSchedule;
            }
        }

        private void btnAddCouple_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditCouplePage(null, _group.id));
        }

        private void LVCouples_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (LVCouples.SelectedItem is Schedule selectedCouple)
            {
                if (selectedCouple != null) NavigationService.Navigate(new AddEditCouplePage(selectedCouple, _group.id));
            }
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            using (var context = new collegeEntities())
            {
                if (Visibility == Visibility.Visible)
                {
                    context.ChangeTracker.Entries().ToList().ForEach(p => p.Reload());
                    LoadData();
                }
            }
        }
    }
}
