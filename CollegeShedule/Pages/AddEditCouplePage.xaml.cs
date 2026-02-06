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
    /// Логика взаимодействия для AddEditCouplePage.xaml
    /// </summary>
    public partial class AddEditCouplePage : Page
    {
        Schedule _couple = new Schedule();

        public AddEditCouplePage(Schedule couple, long groupId)
        {
            InitializeComponent();
            _couple = couple;
        }
    }
}
