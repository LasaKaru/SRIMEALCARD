using System.Windows;

namespace SRIMEALCARD
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            txtUsername.Focus();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string user = txtUsername.Text.Trim();

            if (string.IsNullOrEmpty(user))
            {
                MessageBox.Show("Please enter a username.");
                return;
            }

            // 1. Log the Login Action
            Logger.WriteLog(user, "Logged In Successfully");

            // 2. Open Main Window and pass the Username
            MainWindow main = new MainWindow(user);
            main.Show();

            // 3. Close Login Window
            this.Close();
        }
    }
}
