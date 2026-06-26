using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AnketaApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Кнопка "Очистить поля" — очищает все поля анкеты и сообщения об ошибках
        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            TbFio.Text = string.Empty;
            TbAddress.Text = string.Empty;
            TbSeries.Text = string.Empty;
            TbNumber.Text = string.Empty;
            TbIssuedBy.Text = string.Empty;

            DpBirth.SelectedDate = null;
            DpIssue.SelectedDate = null;

            ClearErrors();
        }

        private void ClearErrors()
        {
            ErrFio.Text = string.Empty;
            ErrBirth.Text = string.Empty;
            ErrAddress.Text = string.Empty;
            ErrSeries.Text = string.Empty;
            ErrNumber.Text = string.Empty;
            ErrIssue.Text = string.Empty;
            ErrIssuedBy.Text = string.Empty;
            ErrCommon.Text = string.Empty;
        }

        // Кнопка "Проверить / Сохранить" — выполняет валидацию всех полей
        private void BtnSubmit_Click(object sender, RoutedEventArgs e)
        {
            ClearErrors();
            bool isValid = true;

            // Проверка ФИО - не пустое поле
            if (string.IsNullOrWhiteSpace(TbFio.Text))
            {
                ErrFio.Text = "Поле не должно быть пустым";
                isValid = false;
            }

            // Проверка адреса - не пустое поле
            if (string.IsNullOrWhiteSpace(TbAddress.Text))
            {
                ErrAddress.Text = "Поле не должно быть пустым";
                isValid = false;
            }

            // Проверка серии - не пустое поле и только цифры
            string series = TbSeries.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(series))
            {
                ErrSeries.Text = "Поле не должно быть пустым";
                isValid = false;
            }
            else if (!series.All(char.IsDigit))
            {
                ErrSeries.Text = "Серия должна содержать только цифры";
                isValid = false;
            }

            // Проверка номера - не пустое поле и только цифры
            string number = TbNumber.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(number))
            {
                ErrNumber.Text = "Поле не должно быть пустым";
                isValid = false;
            }
            else if (!number.All(char.IsDigit))
            {
                ErrNumber.Text = "Номер должен содержать только цифры";
                isValid = false;
            }

            // Проверка "Кем выдан" - не пустое поле
            if (string.IsNullOrWhiteSpace(TbIssuedBy.Text))
            {
                ErrIssuedBy.Text = "Поле не должно быть пустым";
                isValid = false;
            }

            // Проверка даты рождения - не пустая
            if (DpBirth.SelectedDate == null)
            {
                ErrBirth.Text = "Укажите дату рождения";
                isValid = false;
            }

            // Проверка даты выдачи - не пустая
            if (DpIssue.SelectedDate == null)
            {
                ErrIssue.Text = "Укажите дату выдачи";
                isValid = false;
            }

            // Проверка: дата рождения и дата выдачи не должны совпадать
            if (DpBirth.SelectedDate != null && DpIssue.SelectedDate != null)
            {
                DateTime birth = DpBirth.SelectedDate.Value;
                DateTime issue = DpIssue.SelectedDate.Value;

                if (birth.Date == issue.Date)
                {
                    ErrCommon.Text = "Дата рождения и дата выдачи не должны совпадать";
                    isValid = false;
                }
                else if (issue.Date < birth.Date)
                {
                    // дополнительная логическая проверка: документ не может быть выдан раньше рождения
                    ErrIssue.Text = "Дата выдачи не может быть раньше даты рождения";
                    isValid = false;
                }
            }

            if (isValid)
            {
                MessageBox.Show(
                    "Анкета заполнена корректно!",
                    "Успех",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
    }
}
