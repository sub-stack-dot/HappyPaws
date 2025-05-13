using System.Windows;

namespace HappyPaws
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            LoginNew loginWindow = new LoginNew();

            loginWindow.Show();

            this.Close();
        }
    }
}