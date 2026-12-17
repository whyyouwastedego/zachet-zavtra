using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace FurnitureFactory
{
    public class RegisterForm : Form
    {
        private TextBox nameBox;
        private TextBox loginBox;
        private TextBox passwordBox;

        public RegisterForm()
        {
            Text = "Регистрация";
            Size = new Size(390, 300);
            StartPosition = FormStartPosition.CenterParent;

            Label nameLabel = new Label { Text = "ФИО", Left = 30, Top = 35, Width = 90 };
            nameBox = new TextBox { Left = 125, Top = 32, Width = 210 };
            Label loginLabel = new Label { Text = "Логин", Left = 30, Top = 80, Width = 90 };
            loginBox = new TextBox { Left = 125, Top = 77, Width = 210 };
            Label passwordLabel = new Label { Text = "Пароль", Left = 30, Top = 125, Width = 90 };
            passwordBox = new TextBox { Left = 125, Top = 122, Width = 210, UseSystemPasswordChar = true };

            Button registerButton = new Button { Text = "Зарегистрироваться", Left = 125, Top = 175, Width = 150 };
            registerButton.Click += RegisterButton_Click;

            Controls.AddRange(new Control[] { nameLabel, nameBox, loginLabel, loginBox, passwordLabel, passwordBox, registerButton });
        }

        private void RegisterButton_Click(object sender, EventArgs e)
        {
            if (nameBox.Text.Trim() == "" || loginBox.Text.Trim() == "" || passwordBox.Text == "")
            {
                MessageBox.Show("Заполни все поля.");
                return;
            }

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE Login = @login";
                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@login", loginBox.Text.Trim());

                        if ((int)checkCommand.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("Такой логин уже существует.");
                            return;
                        }
                    }

                    string insertQuery = "INSERT INTO Users (FullName, Login, PasswordHash) VALUES (@name, @login, @password)";
                    using (SqlCommand command = new SqlCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@name", nameBox.Text.Trim());
                        command.Parameters.AddWithValue("@login", loginBox.Text.Trim());
                        command.Parameters.AddWithValue("@password", Database.GetPasswordHash(passwordBox.Text));
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Регистрация прошла успешно.");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка регистрации: " + ex.Message);
            }
        }
    }
}
