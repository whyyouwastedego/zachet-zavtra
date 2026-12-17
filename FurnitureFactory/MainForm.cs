using System.Drawing;
using System.Windows.Forms;

namespace FurnitureFactory
{
    public class MainForm : Form
    {
        public MainForm()
        {
            Text = "Мебельная фабрика";
            Size = new Size(600, 400);
            StartPosition = FormStartPosition.CenterScreen;

            Label title = new Label
            {
                Text = "Информационная система мебельной фабрики",
                Left = 35,
                Top = 35,
                Width = 520,
                Height = 35,
                Font = new Font("Arial", 15, FontStyle.Bold)
            };

            Label info = new Label
            {
                Text = "Вход выполнен успешно.\nЗдесь будут размещены разделы работы с мебелью, материалами, покупателями, заказами и доставками.",
                Left = 35,
                Top = 100,
                Width = 520,
                Height = 100
            };

            Controls.Add(title);
            Controls.Add(info);
        }
    }
}
