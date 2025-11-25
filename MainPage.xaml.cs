
namespace MauiApp2
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            ClearForm();
        }
        private void OnClearClicked(object sender, EventArgs e)
        {
            ClearForm();
            DisplayAlert("Успех", "Форма очищена", "OK");
        }
        private void OnSaveClicked(object sender, EventArgs e)
        {
            string name = NameEntry.Text;
            string email = EmailEntry.Text;
            string phone = PhoneEntry.Text;
            DateTime birthDate = BirthDatePicker.Date;

            if (string.IsNullOrWhiteSpace(name))
            {
                DisplayAlert("Ошибка", "Поле 'Имя' обязательно для заполнения", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                DisplayAlert("Ошибка", "Поле 'Электронная почта' обязательно для заполнения", "OK");
                return;
            }
            ShowSavedData(name, email, phone, birthDate);
            DisplayAlert("Успех", "Профиль сохранен!", "OK");
        }
        private void ClearForm()
        {
            NameEntry.Text = string.Empty;
            EmailEntry.Text = string.Empty;
            PhoneEntry.Text = string.Empty;
            BirthDatePicker.Date = DateTime.Now;
            DataFrame.IsVisible = false;
        }
        private void ShowSavedData(string name, string email, string phone, DateTime birthDate)
        {
            string phoneDisplay = string.IsNullOrWhiteSpace(phone) ? "не указан" : phone;

            ProfileDataLabel.Text = $"Имя: {name}\n" +
                                   $"Email: {email}\n" +
                                   $"Телефон: {phoneDisplay}\n" +
                                   $"Дата рождения: {birthDate:dd.MM.yyyy}";

            DataFrame.IsVisible = true;
        }
    }
}
