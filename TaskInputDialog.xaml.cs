using System.Windows;

namespace Presniakova
{
    public partial class TaskInputDialog : Window
    {
        public string? TaskTitle { get; private set; }
        public string? TaskDescription { get; private set; }

        public TaskInputDialog()
        {
            InitializeComponent();
            TitleTextBox.Focus();
        }

        private void OK_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                MessageBox.Show("Введите название задачи");
                return;
            }

            TaskTitle = TitleTextBox.Text;
            TaskDescription = DescriptionTextBox.Text;
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}

