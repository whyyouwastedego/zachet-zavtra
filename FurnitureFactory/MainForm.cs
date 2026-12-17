using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace FurnitureFactory
{
    public class MainForm : Form
    {
        private DataGridView furnitureGrid;
        private TextBox nameBox;
        private TextBox descriptionBox;
        private TextBox priceBox;
        private TextBox quantityBox;

        public MainForm()
        {
            Text = "Мебельная фабрика - Каталог мебели";
            Size = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;

            Label title = new Label
            {
                Text = "Каталог мебели",
                Left = 20,
                Top = 15,
                Width = 400,
                Height = 35,
                Font = new Font("Arial", 18, FontStyle.Bold)
            };

            furnitureGrid = new DataGridView
            {
                Left = 20,
                Top = 60,
                Width = 840,
                Height = 300,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            furnitureGrid.SelectionChanged += FurnitureGrid_SelectionChanged;

            Label nameLabel = new Label { Text = "Название", Left = 20, Top = 380, Width = 100 };
            nameBox = new TextBox { Left = 125, Top = 377, Width = 250 };
            Label descriptionLabel = new Label { Text = "Описание", Left = 400, Top = 380, Width = 100 };
            descriptionBox = new TextBox { Left = 505, Top = 377, Width = 355 };

            Label priceLabel = new Label { Text = "Цена", Left = 20, Top = 415, Width = 100 };
            priceBox = new TextBox { Left = 125, Top = 412, Width = 250 };
            Label quantityLabel = new Label { Text = "Количество", Left = 400, Top = 415, Width = 100 };
            quantityBox = new TextBox { Left = 505, Top = 412, Width = 120 };

            Button addButton = new Button { Text = "Добавить", Left = 20, Top = 465, Width = 120 };
            addButton.Click += AddButton_Click;

            Button editButton = new Button { Text = "Изменить", Left = 150, Top = 465, Width = 120 };
            editButton.Click += EditButton_Click;

            Button deleteButton = new Button { Text = "Удалить", Left = 280, Top = 465, Width = 120 };
            deleteButton.Click += DeleteButton_Click;

            Button refreshButton = new Button { Text = "Обновить", Left = 410, Top = 465, Width = 120 };
            refreshButton.Click += (sender, e) => LoadFurniture();

            Controls.AddRange(new Control[]
            {
                title, furnitureGrid, nameLabel, nameBox, descriptionLabel,
                descriptionBox, priceLabel, priceBox, quantityLabel, quantityBox,
                addButton, editButton, deleteButton, refreshButton
            });

            LoadFurniture();
        }

        private void LoadFurniture()
        {
            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    string query = "SELECT FurnitureID, FurnitureName, Description, Price, StockQuantity FROM Furniture";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    furnitureGrid.DataSource = table;

                    furnitureGrid.Columns["FurnitureID"].HeaderText = "Код";
                    furnitureGrid.Columns["FurnitureName"].HeaderText = "Название";
                    furnitureGrid.Columns["Description"].HeaderText = "Описание";
                    furnitureGrid.Columns["Price"].HeaderText = "Цена";
                    furnitureGrid.Columns["StockQuantity"].HeaderText = "Количество";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить мебель: " + ex.Message);
            }
        }

        private void FurnitureGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (furnitureGrid.CurrentRow == null || furnitureGrid.CurrentRow.IsNewRow)
            {
                return;
            }

            nameBox.Text = Convert.ToString(furnitureGrid.CurrentRow.Cells["FurnitureName"].Value);
            descriptionBox.Text = Convert.ToString(furnitureGrid.CurrentRow.Cells["Description"].Value);
            priceBox.Text = Convert.ToString(furnitureGrid.CurrentRow.Cells["Price"].Value);
            quantityBox.Text = Convert.ToString(furnitureGrid.CurrentRow.Cells["StockQuantity"].Value);
        }

        private bool CheckFields(out decimal price, out int quantity)
        {
            price = 0;
            quantity = 0;

            if (nameBox.Text.Trim() == "")
            {
                MessageBox.Show("Введи название мебели.");
                return false;
            }

            if (!decimal.TryParse(priceBox.Text, out price) || price < 0)
            {
                MessageBox.Show("Введи правильную цену.");
                return false;
            }

            if (!int.TryParse(quantityBox.Text, out quantity) || quantity < 0)
            {
                MessageBox.Show("Введи правильное количество.");
                return false;
            }

            return true;
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            decimal price;
            int quantity;

            if (!CheckFields(out price, out quantity))
            {
                return;
            }

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    string query = "INSERT INTO Furniture (FurnitureName, Description, Price, StockQuantity) VALUES (@name, @description, @price, @quantity)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@name", nameBox.Text.Trim());
                        command.Parameters.AddWithValue("@description", descriptionBox.Text.Trim());
                        command.Parameters.AddWithValue("@price", price);
                        command.Parameters.AddWithValue("@quantity", quantity);
                        command.ExecuteNonQuery();
                    }
                }

                ClearFields();
                LoadFurniture();
                MessageBox.Show("Мебель добавлена.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message);
            }
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            if (furnitureGrid.CurrentRow == null)
            {
                MessageBox.Show("Выбери мебель в таблице.");
                return;
            }

            decimal price;
            int quantity;

            if (!CheckFields(out price, out quantity))
            {
                return;
            }

            int id = Convert.ToInt32(furnitureGrid.CurrentRow.Cells["FurnitureID"].Value);

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    string query = "UPDATE Furniture SET FurnitureName = @name, Description = @description, Price = @price, StockQuantity = @quantity WHERE FurnitureID = @id";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@name", nameBox.Text.Trim());
                        command.Parameters.AddWithValue("@description", descriptionBox.Text.Trim());
                        command.Parameters.AddWithValue("@price", price);
                        command.Parameters.AddWithValue("@quantity", quantity);
                        command.Parameters.AddWithValue("@id", id);
                        command.ExecuteNonQuery();
                    }
                }

                LoadFurniture();
                MessageBox.Show("Данные обновлены.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения: " + ex.Message);
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (furnitureGrid.CurrentRow == null)
            {
                MessageBox.Show("Выбери мебель в таблице.");
                return;
            }

            int id = Convert.ToInt32(furnitureGrid.CurrentRow.Cells["FurnitureID"].Value);

            if (MessageBox.Show("Удалить выбранную мебель?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    string query = "DELETE FROM Furniture WHERE FurnitureID = @id";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        command.ExecuteNonQuery();
                    }
                }

                ClearFields();
                LoadFurniture();
                MessageBox.Show("Мебель удалена.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления. Возможно, эта мебель уже добавлена в заказ или связана с материалами.\n" + ex.Message);
            }
        }

        private void ClearFields()
        {
            nameBox.Clear();
            descriptionBox.Clear();
            priceBox.Clear();
            quantityBox.Clear();
        }
    }
}