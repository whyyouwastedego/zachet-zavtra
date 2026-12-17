using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace FurnitureFactory
{
    public class LoginForm : Form
    {
        private TextBox loginBox;
        private TextBox passwordBox;

        public LoginForm()
        {
            Text = "Мебельная фабрика - Вход";
            Size = new Size(380, 260);
            StartPosition = FormStartPosition.CenterScreen;

            Label title = new Label { Text = "Мебельная фабрика", Left = 35, Top = 20, Width = 300, Height = 30, Font = new Font("Arial", 16, FontStyle.Bold) };
            Label loginLabel = new Label { Text = "Логин", Left = 35, Top = 75, Width = 90 };
            loginBox = new TextBox { Left = 130, Top = 72, Width = 190 };
            Label passwordLabel = new Label { Text = "Пароль", Left = 35, Top = 110, Width = 90 };
            passwordBox = new TextBox { Left = 130, Top = 107, Width = 190, UseSystemPasswordChar = true };

            Button loginButton = new Button { Text = "Войти", Left = 130, Top = 150, Width = 90 };
            loginButton.Click += LoginButton_Click;

            Button registerButton = new Button { Text = "Регистрация", Left = 225, Top = 150, Width = 95 };
            registerButton.Click += RegisterButton_Click;

            Controls.AddRange(new Control[] { title, loginLabel, loginBox, passwordLabel, passwordBox, loginButton, registerButton });
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            string passwordHash = Database.GetPasswordHash(passwordBox.Text);

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT COUNT(*) FROM Users WHERE Login = @login AND PasswordHash = @password";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@login", loginBox.Text);
                        command.Parameters.AddWithValue("@password", passwordHash);

                        int count = (int)command.ExecuteScalar();

                        if (count > 0)
                        {
                            Hide();
                            new MainForm().ShowDialog();
                            Close();
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось подключиться к базе данных. Проверь подключение.\n" + ex.Message);
            }
        }

        private void RegisterButton_Click(object sender, EventArgs e)
        {
            using (RegisterForm form = new RegisterForm())
            {
                form.ShowDialog();
            }
        }
    }
}
