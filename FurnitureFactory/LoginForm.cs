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

#if EXAM_FEATURES
        // Поля капчи-пазла; этот блок отключён до включения EXAM_FEATURES.
        private int target;
        private readonly Random rnd = new Random();
        private readonly PictureBox picCaptcha = new PictureBox
        {
            Left = 80, Top = 145, Size = new Size(220, 220)
        };
        private readonly TrackBar trackCaptcha = new TrackBar
        {
            Left = 80, Top = 370, Width = 220,
            Maximum = 180, TickStyle = TickStyle.None
        };
        private readonly PictureBox piece = new PictureBox
        {
            Size = new Size(40, 40)
        };
#endif

        public LoginForm()
        {
            Text = "Мебельная фабрика - Вход";
#if EXAM_FEATURES
            ClientSize = new Size(380, 470);
#else
            Size = new Size(380, 240);
#endif
            StartPosition = FormStartPosition.CenterScreen;

            Label title = new Label { Text = "Мебельная фабрика", Left = 35, Top = 20, Width = 300, Height = 30, Font = new Font("Arial", 16, FontStyle.Bold) };
            Label loginLabel = new Label { Text = "Логин", Left = 35, Top = 75, Width = 90 };
            loginBox = new TextBox { Left = 130, Top = 72, Width = 190 };
            Label passwordLabel = new Label { Text = "Пароль", Left = 35, Top = 110, Width = 90 };
            passwordBox = new TextBox { Left = 130, Top = 107, Width = 190, UseSystemPasswordChar = true };

            Button loginButton = new Button { Text = "Войти", Left = 130, Top = 150, Width = 90 };
            loginButton.Click += LoginButton_Click;
#if EXAM_FEATURES
            loginButton.Top = 420;
#endif

            Controls.AddRange(new Control[] { title, loginLabel, loginBox, passwordLabel, passwordBox, loginButton });
#if EXAM_FEATURES
            // Подвижный кусок вложен в основную картинку; ползунок двигает его по X.
            picCaptcha.Controls.Add(piece);
            Controls.AddRange(new Control[] { picCaptcha, trackCaptcha });
            trackCaptcha.ValueChanged += (s, e) =>
                piece.Left = trackCaptcha.Value;
            NewCaptcha();
#endif
        }

#if EXAM_FEATURES
        // Новый вырез с произвольной координатой X.
        private void NewCaptcha()
        {
            using (var src = Image.FromFile(System.IO.Path.Combine(
                Application.StartupPath, "captcha.jpg")))
            {
                var bmp = new Bitmap(src, 220, 220);
                target = rnd.Next(50, 170);
                piece.Image?.Dispose();
                piece.Image = bmp.Clone(
                    new Rectangle(target, 90, 40, 40), bmp.PixelFormat);
                using (var g = Graphics.FromImage(bmp))
                    g.FillRectangle(Brushes.Gray, target, 90, 40, 40);
                picCaptcha.Image?.Dispose();
                picCaptcha.Image = bmp;
            }

            trackCaptcha.Value = 0;
            piece.Location = new Point(0, 90);
        }
#endif

        private void LoginButton_Click(object sender, EventArgs e)
        {
#if EXAM_FEATURES
            // Сначала проверяем совпадение кусочка; до БД при ошибке не доходим.
            if (Math.Abs(trackCaptcha.Value - target) > 3)
            {
                MessageBox.Show("Неверная капча");
                NewCaptcha();
                return;
            }
#endif
            string passwordHash = Database.GetPasswordHash(passwordBox.Text);

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
#if EXAM_FEATURES
                    // Получаем роль только по правильному логину и хешу пароля.
                    string query = "SELECT [Role] FROM dbo.Users WHERE Login = @login AND PasswordHash = @password";
#else
                    string query = "SELECT COUNT(*) FROM Users WHERE Login = @login AND PasswordHash = @password";
#endif

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@login", loginBox.Text);
                        command.Parameters.AddWithValue("@password", passwordHash);

#if EXAM_FEATURES
                        string role = command.ExecuteScalar() as string;
                        if (role == "Admin" || role == "User")
                        {
                            Hide();
                            new MainForm(role).ShowDialog();
                            Close();
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль.");
                            NewCaptcha();
                        }
#else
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
#endif
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось подключиться к базе данных. Проверь подключение.\n" + ex.Message);
            }
        }
    }
}