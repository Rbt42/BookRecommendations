using System;
using System.Windows.Forms;

namespace BookRecommendations
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _auth = new AuthService();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Введите email.");
                return;
            }

            var user = _auth.Login(txtEmail.Text.Trim());
            if (user == null)
            {
                MessageBox.Show("Пользователь не найден.");
                return;
            }

            if (user.Role == "admin")
            {
                var adminForm = new AdminForm();
                adminForm.Show();
            }
            else
            {
                var mainForm = new MainForm(user.UserId);
                mainForm.Show();
            }

            this.Hide();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Введите email.");
                return;
            }

            _auth.Register("Новый пользователь", txtEmail.Text.Trim());
            MessageBox.Show("Пользователь зарегистрирован. Теперь войдите.");
        }
        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}