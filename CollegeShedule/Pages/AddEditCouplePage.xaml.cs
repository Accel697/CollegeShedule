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

            using (var context = new collegeEntities())
            {
                var disciplines = context.Discipline.ToList();
                cbDiscipline.ItemsSource = disciplines;
                var teachers = context.Teacher.ToList();
                cbTeacher.ItemsSource = teachers;
                var classrooms = context.Classroom.ToList();
                cbClassroom.ItemsSource = classrooms;
                var days = context.DayOfWeek.ToList();
                cbDay.ItemsSource = days;
                var times = context.Couple.ToList();
                cbTime.ItemsSource = times;
            }

            if (couple != null)
            {
                _couple = couple;
                btnDelete.Visibility = Visibility.Visible;
            }

            _couple.group_id = groupId;
            DataContext = _couple;
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new collegeEntities())
            {
                try
                {
                    if (MessageBox.Show($"Вы действительно хотите удалить данную пару?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                    {
                        if (context.Grade.Any(g => g.shedule_id == _couple.id))
                        {
                            MessageBox.Show($"У данной пары есть данные в таблице оценок, ее нельзя удалить", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        var coupleInDb = context.Schedule.FirstOrDefault(s => s.id == _couple.id);

                        if (coupleInDb == null)
                        {
                            MessageBox.Show("Пара не найдена в базе данных", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        context.Schedule.Remove(coupleInDb);
                        context.SaveChanges();
                        MessageBox.Show("Пара успешно удалена`", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                        NavigationService.GoBack();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new collegeEntities())
            {
                var (isValid, errors) = Validation();

                if (!isValid)
                {
                    MessageBox.Show(string.Join("\n", errors), "Ошибки валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                try
                {
                    if (_couple.id == 0)
                    {
                        context.Schedule.Add(_couple);
                        NavigationService.GoBack();
                    }
                    else
                    {
                        var coupleInDb = context.Schedule.FirstOrDefault(s => s.id == _couple.id);

                        if (coupleInDb == null)
                        {
                            MessageBox.Show("Пара не найдена в базе данных", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        coupleInDb.discipline_id = _couple.discipline_id;
                        coupleInDb.teacher_id = _couple.teacher_id;
                        coupleInDb.classroom_id = _couple.classroom_id;
                        coupleInDb.day_of_week_id = _couple.day_of_week_id;
                        coupleInDb.couple_id = _couple.couple_id;
                    }

                    context.SaveChanges();
                    MessageBox.Show("Данные сохранены!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private (bool isValid, List<string> errors) Validation()
        {
            List<string> errors = new List<string>();

            if (_couple.discipline_id == 0)
                errors.Add("Выберите предмет");

            if (_couple.teacher_id == 0)
                errors.Add("Выберите преподавателя");

            if (_couple.classroom_id == 0)
                errors.Add("Выберите аудиторию");

            if (_couple.day_of_week_id == 0)
                errors.Add("Выберите день недели");

            if (_couple.couple_id == 0)
                errors.Add("Выберите время");

            return (errors.Count == 0, errors);
        }
    }
}
