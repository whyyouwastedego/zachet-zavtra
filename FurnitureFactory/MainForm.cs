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
        private TextBox nameBox, descriptionBox, priceBox, quantityBox;

        private DataGridView materialsGrid;
        private ComboBox furnitureBox;
        private TextBox materialNameBox, materialQuantityBox;

        private DataGridView customersGrid;
        private TextBox customerNameBox, customerPhoneBox, customerAddressBox;

        private DataGridView ordersGrid;
        private ComboBox orderCustomerBox, orderStatusBox;
        private DateTimePicker orderDatePicker;

        public MainForm()
        {
            Text = "Мебельная фабрика";
            Size = new Size(950, 650);
            StartPosition = FormStartPosition.CenterScreen;

            TabControl tabs = new TabControl
            {
                Dock = DockStyle.Fill
            };

            TabPage furnitureTab = new TabPage("Мебель");
            TabPage materialsTab = new TabPage("Материалы");
            TabPage customersTab = new TabPage("Покупатели");
            TabPage ordersTab = new TabPage("Заказы");

            BuildFurnitureTab(furnitureTab);
            BuildMaterialsTab(materialsTab);
            BuildCustomersTab(customersTab);
            BuildOrdersTab(ordersTab);

            tabs.TabPages.Add(furnitureTab);
            tabs.TabPages.Add(materialsTab);
            tabs.TabPages.Add(customersTab);
            tabs.TabPages.Add(ordersTab);
            Controls.Add(tabs);

            LoadFurniture();
            LoadFurnitureForComboBox();
            LoadMaterials();
            LoadCustomers();
            LoadCustomersForOrders();
            LoadOrders();
        }

        // Создаём вкладку с каталогом мебели.
        private void BuildFurnitureTab(TabPage tab)
        {
            Label title = new Label
            {
                Text = "Каталог мебели",
                Left = 20, Top = 15, Width = 400, Height = 35,
                Font = new Font("Arial", 18, FontStyle.Bold)
            };

            furnitureGrid = new DataGridView
            {
                Left = 20, Top = 60, Width = 880, Height = 300,
                ReadOnly = true, AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            furnitureGrid.SelectionChanged += FurnitureGrid_SelectionChanged;

            tab.Controls.AddRange(new Control[]
            {
                title, furnitureGrid,
                new Label { Text = "Название", Left = 20, Top = 380, Width = 100 },
                nameBox = new TextBox { Left = 125, Top = 377, Width = 250 },
                new Label { Text = "Описание", Left = 400, Top = 380, Width = 100 },
                descriptionBox = new TextBox { Left = 505, Top = 377, Width = 395 },
                new Label { Text = "Цена", Left = 20, Top = 415, Width = 100 },
                priceBox = new TextBox { Left = 125, Top = 412, Width = 250 },
                new Label { Text = "Количество", Left = 400, Top = 415, Width = 100 },
                quantityBox = new TextBox { Left = 505, Top = 412, Width = 150 }
            });

            Button addButton = new Button { Text = "Добавить", Left = 20, Top = 465, Width = 120 };
            addButton.Click += AddFurniture_Click;
            Button editButton = new Button { Text = "Изменить", Left = 150, Top = 465, Width = 120 };
            editButton.Click += EditFurniture_Click;
            Button deleteButton = new Button { Text = "Удалить", Left = 280, Top = 465, Width = 120 };
            deleteButton.Click += DeleteFurniture_Click;
            Button refreshButton = new Button { Text = "Обновить", Left = 410, Top = 465, Width = 120 };
            refreshButton.Click += (sender, e) => LoadFurniture();

            tab.Controls.AddRange(new Control[] { addButton, editButton, deleteButton, refreshButton });
        }

        // Создаём вкладку для материалов, связанных с конкретной мебелью.
        private void BuildMaterialsTab(TabPage tab)
        {
            Label title = new Label
            {
                Text = "Материалы для мебели",
                Left = 20, Top = 15, Width = 450, Height = 35,
                Font = new Font("Arial", 18, FontStyle.Bold)
            };

            materialsGrid = new DataGridView
            {
                Left = 20, Top = 60, Width = 880, Height = 300,
                ReadOnly = true, AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            materialsGrid.SelectionChanged += MaterialsGrid_SelectionChanged;

            furnitureBox = new ComboBox
            {
                Left = 125, Top = 377, Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            materialNameBox = new TextBox { Left = 125, Top = 415, Width = 300 };
            materialQuantityBox = new TextBox { Left = 555, Top = 415, Width = 150 };

            tab.Controls.AddRange(new Control[]
            {
                title, materialsGrid,
                new Label { Text = "Для мебели", Left = 20, Top = 380, Width = 100 },
                furnitureBox,
                new Label { Text = "Материал", Left = 20, Top = 418, Width = 100 },
                materialNameBox,
                new Label { Text = "Количество", Left = 450, Top = 418, Width = 100 },
                materialQuantityBox
            });

            Button addButton = new Button { Text = "Добавить", Left = 20, Top = 465, Width = 120 };
            addButton.Click += AddMaterial_Click;
            Button editButton = new Button { Text = "Изменить", Left = 150, Top = 465, Width = 120 };
            editButton.Click += EditMaterial_Click;
            Button deleteButton = new Button { Text = "Удалить", Left = 280, Top = 465, Width = 120 };
            deleteButton.Click += DeleteMaterial_Click;
            Button refreshButton = new Button { Text = "Обновить", Left = 410, Top = 465, Width = 120 };
            refreshButton.Click += (sender, e) =>
            {
                LoadFurnitureForComboBox();
                LoadMaterials();
            };

            tab.Controls.AddRange(new Control[] { addButton, editButton, deleteButton, refreshButton });
        }

        // Создаём вкладку для управления покупателями.
        private void BuildCustomersTab(TabPage tab)
        {
            Label title = new Label
            {
                Text = "Покупатели",
                Left = 20, Top = 15, Width = 400, Height = 35,
                Font = new Font("Arial", 18, FontStyle.Bold)
            };

            customersGrid = new DataGridView
            {
                Left = 20, Top = 60, Width = 880, Height = 300,
                ReadOnly = true, AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            customersGrid.SelectionChanged += CustomersGrid_SelectionChanged;

            customerNameBox = new TextBox { Left = 125, Top = 377, Width = 300 };
            customerPhoneBox = new TextBox { Left = 555, Top = 377, Width = 250 };
            customerAddressBox = new TextBox { Left = 125, Top = 415, Width = 680 };

            tab.Controls.AddRange(new Control[]
            {
                title, customersGrid,
                new Label { Text = "ФИО", Left = 20, Top = 380, Width = 100 },
                customerNameBox,
                new Label { Text = "Телефон", Left = 450, Top = 380, Width = 100 },
                customerPhoneBox,
                new Label { Text = "Адрес", Left = 20, Top = 418, Width = 100 },
                customerAddressBox
            });

            Button addButton = new Button { Text = "Добавить", Left = 20, Top = 465, Width = 120 };
            addButton.Click += AddCustomer_Click;
            Button editButton = new Button { Text = "Изменить", Left = 150, Top = 465, Width = 120 };
            editButton.Click += EditCustomer_Click;
            Button deleteButton = new Button { Text = "Удалить", Left = 280, Top = 465, Width = 120 };
            deleteButton.Click += DeleteCustomer_Click;
            Button refreshButton = new Button { Text = "Обновить", Left = 410, Top = 465, Width = 120 };
            refreshButton.Click += (sender, e) => LoadCustomers();

            tab.Controls.AddRange(new Control[] { addButton, editButton, deleteButton, refreshButton });
        }

        // Создаём вкладку для управления заказами.
        private void BuildOrdersTab(TabPage tab)
        {
            Label title = new Label
            {
                Text = "Заказы покупателей",
                Left = 20, Top = 15, Width = 450, Height = 35,
                Font = new Font("Arial", 18, FontStyle.Bold)
            };

            ordersGrid = new DataGridView
            {
                Left = 20, Top = 60, Width = 880, Height = 300,
                ReadOnly = true, AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            ordersGrid.SelectionChanged += OrdersGrid_SelectionChanged;

            orderCustomerBox = new ComboBox
            {
                Left = 125, Top = 377, Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            orderDatePicker = new DateTimePicker
            {
                Left = 555, Top = 377, Width = 250,
                Format = DateTimePickerFormat.Short
            };

            orderStatusBox = new ComboBox
            {
                Left = 125, Top = 415, Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            orderStatusBox.Items.AddRange(new object[]
            {
                "Новый", "В производстве", "Готов", "Передан в доставку", "Выполнен", "Отменён"
            });
            orderStatusBox.SelectedIndex = 0;

            tab.Controls.AddRange(new Control[]
            {
                title, ordersGrid,
                new Label { Text = "Покупатель", Left = 20, Top = 380, Width = 100 },
                orderCustomerBox,
                new Label { Text = "Дата заказа", Left = 450, Top = 380, Width = 100 },
                orderDatePicker,
                new Label { Text = "Статус", Left = 20, Top = 418, Width = 100 },
                orderStatusBox
            });

            Button addButton = new Button { Text = "Добавить", Left = 20, Top = 465, Width = 120 };
            addButton.Click += AddOrder_Click;
            Button editButton = new Button { Text = "Изменить", Left = 150, Top = 465, Width = 120 };
            editButton.Click += EditOrder_Click;
            Button deleteButton = new Button { Text = "Удалить", Left = 280, Top = 465, Width = 120 };
            deleteButton.Click += DeleteOrder_Click;
            Button refreshButton = new Button { Text = "Обновить", Left = 410, Top = 465, Width = 120 };
            refreshButton.Click += (sender, e) =>
            {
                LoadCustomersForOrders();
                LoadOrders();
            };

            tab.Controls.AddRange(new Control[] { addButton, editButton, deleteButton, refreshButton });
        }

        // Загружаем покупателей в список выбора для заказа.
        private void LoadCustomersForOrders()
        {
            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(
                        "SELECT CustomerID, FullName FROM Customers ORDER BY FullName", connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    orderCustomerBox.DataSource = table;
                    orderCustomerBox.DisplayMember = "FullName";
                    orderCustomerBox.ValueMember = "CustomerID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить покупателей для заказа: " + ex.Message);
            }
        }

        private void LoadOrders()
        {
            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    string query = @"SELECT Orders.OrderID, Orders.CustomerID, Customers.FullName,
                        Orders.OrderDate, Orders.OrderStatus
                        FROM Orders
                        INNER JOIN Customers ON Orders.CustomerID = Customers.CustomerID
                        ORDER BY Orders.OrderDate DESC";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    ordersGrid.DataSource = table;

                    ordersGrid.Columns["OrderID"].HeaderText = "Номер";
                    ordersGrid.Columns["CustomerID"].Visible = false;
                    ordersGrid.Columns["FullName"].HeaderText = "Покупатель";
                    ordersGrid.Columns["OrderDate"].HeaderText = "Дата";
                    ordersGrid.Columns["OrderStatus"].HeaderText = "Статус";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить заказы: " + ex.Message);
            }
        }

        private void OrdersGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (ordersGrid.CurrentRow == null || ordersGrid.CurrentRow.IsNewRow) return;

            orderCustomerBox.SelectedValue = Convert.ToInt32(
                ordersGrid.CurrentRow.Cells["CustomerID"].Value);
            orderDatePicker.Value = Convert.ToDateTime(
                ordersGrid.CurrentRow.Cells["OrderDate"].Value);
            orderStatusBox.SelectedItem = Convert.ToString(
                ordersGrid.CurrentRow.Cells["OrderStatus"].Value);

            if (orderStatusBox.SelectedIndex == -1)
                orderStatusBox.SelectedIndex = 0;
        }

        private bool CheckOrderFields()
        {
            if (orderCustomerBox.SelectedValue == null)
            {
                MessageBox.Show("Сначала добавь покупателя.");
                return false;
            }

            if (orderStatusBox.SelectedItem == null)
            {
                MessageBox.Show("Выбери статус заказа.");
                return false;
            }

            return true;
        }

        private void AddOrder_Click(object sender, EventArgs e)
        {
            if (!CheckOrderFields()) return;

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    string query = @"INSERT INTO Orders (CustomerID, OrderDate, OrderStatus)
                        VALUES (@customerId, @date, @status)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@customerId", Convert.ToInt32(orderCustomerBox.SelectedValue));
                        command.Parameters.AddWithValue("@date", orderDatePicker.Value.Date);
                        command.Parameters.AddWithValue("@status", orderStatusBox.SelectedItem.ToString());
                        command.ExecuteNonQuery();
                    }
                }

                LoadOrders();
                MessageBox.Show("Заказ добавлен.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления заказа: " + ex.Message);
            }
        }

        private void EditOrder_Click(object sender, EventArgs e)
        {
            if (ordersGrid.CurrentRow == null)
            {
                MessageBox.Show("Выбери заказ в таблице.");
                return;
            }
            if (!CheckOrderFields()) return;

            int id = Convert.ToInt32(ordersGrid.CurrentRow.Cells["OrderID"].Value);

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    string query = @"UPDATE Orders SET CustomerID=@customerId,
                        OrderDate=@date, OrderStatus=@status WHERE OrderID=@id";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@customerId", Convert.ToInt32(orderCustomerBox.SelectedValue));
                        command.Parameters.AddWithValue("@date", orderDatePicker.Value.Date);
                        command.Parameters.AddWithValue("@status", orderStatusBox.SelectedItem.ToString());
                        command.Parameters.AddWithValue("@id", id);
                        command.ExecuteNonQuery();
                    }
                }

                LoadOrders();
                MessageBox.Show("Заказ обновлён.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения заказа: " + ex.Message);
            }
        }

        private void DeleteOrder_Click(object sender, EventArgs e)
        {
            if (ordersGrid.CurrentRow == null)
            {
                MessageBox.Show("Выбери заказ в таблице.");
                return;
            }

            int id = Convert.ToInt32(ordersGrid.CurrentRow.Cells["OrderID"].Value);
            if (MessageBox.Show("Удалить выбранный заказ?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(
                        "DELETE FROM Orders WHERE OrderID=@id", connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        command.ExecuteNonQuery();
                    }
                }

                LoadOrders();
                MessageBox.Show("Заказ удалён.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить заказ. Возможно, у него уже есть состав или доставка.\\n" + ex.Message);
            }
        }

        private void LoadCustomers()
        {
            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(
                        "SELECT CustomerID, FullName, Phone, Address FROM Customers ORDER BY CustomerID", connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    customersGrid.DataSource = table;

                    customersGrid.Columns["CustomerID"].HeaderText = "Код";
                    customersGrid.Columns["FullName"].HeaderText = "ФИО";
                    customersGrid.Columns["Phone"].HeaderText = "Телефон";
                    customersGrid.Columns["Address"].HeaderText = "Адрес";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить покупателей: " + ex.Message);
            }
        }

        private void CustomersGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (customersGrid.CurrentRow == null || customersGrid.CurrentRow.IsNewRow) return;

            customerNameBox.Text = Convert.ToString(customersGrid.CurrentRow.Cells["FullName"].Value);
            customerPhoneBox.Text = Convert.ToString(customersGrid.CurrentRow.Cells["Phone"].Value);
            customerAddressBox.Text = Convert.ToString(customersGrid.CurrentRow.Cells["Address"].Value);
        }

        private bool CheckCustomerFields()
        {
            if (customerNameBox.Text.Trim() == "")
            {
                MessageBox.Show("Введи ФИО покупателя.");
                return false;
            }
            return true;
        }

        private void AddCustomer_Click(object sender, EventArgs e)
        {
            if (!CheckCustomerFields()) return;

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    string query = @"INSERT INTO Customers (FullName, Phone, Address)
                        VALUES (@name, @phone, @address)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@name", customerNameBox.Text.Trim());
                        command.Parameters.AddWithValue("@phone", customerPhoneBox.Text.Trim());
                        command.Parameters.AddWithValue("@address", customerAddressBox.Text.Trim());
                        command.ExecuteNonQuery();
                    }
                }

                ClearCustomerFields();
                LoadCustomers();
                MessageBox.Show("Покупатель добавлен.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления покупателя: " + ex.Message);
            }
        }

        private void EditCustomer_Click(object sender, EventArgs e)
        {
            if (customersGrid.CurrentRow == null)
            {
                MessageBox.Show("Выбери покупателя в таблице.");
                return;
            }
            if (!CheckCustomerFields()) return;

            int id = Convert.ToInt32(customersGrid.CurrentRow.Cells["CustomerID"].Value);

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    string query = @"UPDATE Customers SET FullName=@name, Phone=@phone,
                        Address=@address WHERE CustomerID=@id";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@name", customerNameBox.Text.Trim());
                        command.Parameters.AddWithValue("@phone", customerPhoneBox.Text.Trim());
                        command.Parameters.AddWithValue("@address", customerAddressBox.Text.Trim());
                        command.Parameters.AddWithValue("@id", id);
                        command.ExecuteNonQuery();
                    }
                }

                LoadCustomers();
                MessageBox.Show("Данные покупателя обновлены.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения покупателя: " + ex.Message);
            }
        }

        private void DeleteCustomer_Click(object sender, EventArgs e)
        {
            if (customersGrid.CurrentRow == null)
            {
                MessageBox.Show("Выбери покупателя в таблице.");
                return;
            }

            int id = Convert.ToInt32(customersGrid.CurrentRow.Cells["CustomerID"].Value);
            if (MessageBox.Show("Удалить выбранного покупателя?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(
                        "DELETE FROM Customers WHERE CustomerID=@id", connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        command.ExecuteNonQuery();
                    }
                }

                ClearCustomerFields();
                LoadCustomers();
                MessageBox.Show("Покупатель удалён.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить покупателя. Возможно, у него уже есть заказы.\\n" + ex.Message);
            }
        }

        private void ClearCustomerFields()
        {
            customerNameBox.Clear();
            customerPhoneBox.Clear();
            customerAddressBox.Clear();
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

        private void LoadFurnitureForComboBox()
        {
            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(
                        "SELECT FurnitureID, FurnitureName FROM Furniture ORDER BY FurnitureName", connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    furnitureBox.DataSource = table;
                    furnitureBox.DisplayMember = "FurnitureName";
                    furnitureBox.ValueMember = "FurnitureID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить список мебели: " + ex.Message);
            }
        }

        private void LoadMaterials()
        {
            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    string query = @"SELECT Materials.MaterialID, Materials.FurnitureID,
                        Furniture.FurnitureName, Materials.MaterialName, Materials.MaterialQuantity
                        FROM Materials
                        INNER JOIN Furniture ON Materials.FurnitureID = Furniture.FurnitureID";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    materialsGrid.DataSource = table;

                    materialsGrid.Columns["MaterialID"].HeaderText = "Код";
                    materialsGrid.Columns["FurnitureID"].Visible = false;
                    materialsGrid.Columns["FurnitureName"].HeaderText = "Мебель";
                    materialsGrid.Columns["MaterialName"].HeaderText = "Материал";
                    materialsGrid.Columns["MaterialQuantity"].HeaderText = "Количество";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить материалы: " + ex.Message);
            }
        }

        private void FurnitureGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (furnitureGrid.CurrentRow == null || furnitureGrid.CurrentRow.IsNewRow) return;

            nameBox.Text = Convert.ToString(furnitureGrid.CurrentRow.Cells["FurnitureName"].Value);
            descriptionBox.Text = Convert.ToString(furnitureGrid.CurrentRow.Cells["Description"].Value);
            priceBox.Text = Convert.ToString(furnitureGrid.CurrentRow.Cells["Price"].Value);
            quantityBox.Text = Convert.ToString(furnitureGrid.CurrentRow.Cells["StockQuantity"].Value);
        }

        private void MaterialsGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (materialsGrid.CurrentRow == null || materialsGrid.CurrentRow.IsNewRow) return;

            furnitureBox.SelectedValue = Convert.ToInt32(materialsGrid.CurrentRow.Cells["FurnitureID"].Value);
            materialNameBox.Text = Convert.ToString(materialsGrid.CurrentRow.Cells["MaterialName"].Value);
            materialQuantityBox.Text = Convert.ToString(materialsGrid.CurrentRow.Cells["MaterialQuantity"].Value);
        }

        private bool CheckFurnitureFields(out decimal price, out int quantity)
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

        private void AddFurniture_Click(object sender, EventArgs e)
        {
            decimal price;
            int quantity;
            if (!CheckFurnitureFields(out price, out quantity)) return;

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    string query = @"INSERT INTO Furniture
                        (FurnitureName, Description, Price, StockQuantity)
                        VALUES (@name, @description, @price, @quantity)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@name", nameBox.Text.Trim());
                        command.Parameters.AddWithValue("@description", descriptionBox.Text.Trim());
                        command.Parameters.AddWithValue("@price", price);
                        command.Parameters.AddWithValue("@quantity", quantity);
                        command.ExecuteNonQuery();
                    }
                }
                ClearFurnitureFields();
                LoadFurniture();
                LoadFurnitureForComboBox();
                MessageBox.Show("Мебель добавлена.");
            }
            catch (Exception ex) { MessageBox.Show("Ошибка добавления: " + ex.Message); }
        }

        private void EditFurniture_Click(object sender, EventArgs e)
        {
            if (furnitureGrid.CurrentRow == null)
            {
                MessageBox.Show("Выбери мебель в таблице.");
                return;
            }

            decimal price;
            int quantity;
            if (!CheckFurnitureFields(out price, out quantity)) return;
            int id = Convert.ToInt32(furnitureGrid.CurrentRow.Cells["FurnitureID"].Value);

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    string query = @"UPDATE Furniture SET FurnitureName=@name, Description=@description,
                        Price=@price, StockQuantity=@quantity WHERE FurnitureID=@id";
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
                LoadFurnitureForComboBox();
                LoadMaterials();
                MessageBox.Show("Данные обновлены.");
            }
            catch (Exception ex) { MessageBox.Show("Ошибка изменения: " + ex.Message); }
        }

        private void DeleteFurniture_Click(object sender, EventArgs e)
        {
            if (furnitureGrid.CurrentRow == null)
            {
                MessageBox.Show("Выбери мебель в таблице.");
                return;
            }

            int id = Convert.ToInt32(furnitureGrid.CurrentRow.Cells["FurnitureID"].Value);
            if (MessageBox.Show("Удалить выбранную мебель?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(
                        "DELETE FROM Furniture WHERE FurnitureID=@id", connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        command.ExecuteNonQuery();
                    }
                }
                ClearFurnitureFields();
                LoadFurniture();
                LoadFurnitureForComboBox();
                LoadMaterials();
                MessageBox.Show("Мебель удалена.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить мебель. Возможно, она связана с материалами или заказами.\n" + ex.Message);
            }
        }

        private void AddMaterial_Click(object sender, EventArgs e)
        {
            decimal quantity;
            if (furnitureBox.SelectedValue == null)
            {
                MessageBox.Show("Сначала добавь мебель в каталоге.");
                return;
            }
            if (materialNameBox.Text.Trim() == "")
            {
                MessageBox.Show("Введи название материала.");
                return;
            }
            if (!decimal.TryParse(materialQuantityBox.Text, out quantity) || quantity < 0)
            {
                MessageBox.Show("Введи правильное количество материала.");
                return;
            }

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    string query = @"INSERT INTO Materials (FurnitureID, MaterialName, MaterialQuantity)
                        VALUES (@furnitureId, @name, @quantity)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@furnitureId", Convert.ToInt32(furnitureBox.SelectedValue));
                        command.Parameters.AddWithValue("@name", materialNameBox.Text.Trim());
                        command.Parameters.AddWithValue("@quantity", quantity);
                        command.ExecuteNonQuery();
                    }
                }
                materialNameBox.Clear();
                materialQuantityBox.Clear();
                LoadMaterials();
                MessageBox.Show("Материал добавлен.");
            }
            catch (Exception ex) { MessageBox.Show("Ошибка добавления материала: " + ex.Message); }
        }

        private void EditMaterial_Click(object sender, EventArgs e)
        {
            if (materialsGrid.CurrentRow == null)
            {
                MessageBox.Show("Выбери материал в таблице.");
                return;
            }

            decimal quantity;
            if (furnitureBox.SelectedValue == null || materialNameBox.Text.Trim() == "" ||
                !decimal.TryParse(materialQuantityBox.Text, out quantity) || quantity < 0)
            {
                MessageBox.Show("Проверь мебель, название и количество материала.");
                return;
            }

            int id = Convert.ToInt32(materialsGrid.CurrentRow.Cells["MaterialID"].Value);
            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    string query = @"UPDATE Materials SET FurnitureID=@furnitureId,
                        MaterialName=@name, MaterialQuantity=@quantity WHERE MaterialID=@id";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@furnitureId", Convert.ToInt32(furnitureBox.SelectedValue));
                        command.Parameters.AddWithValue("@name", materialNameBox.Text.Trim());
                        command.Parameters.AddWithValue("@quantity", quantity);
                        command.Parameters.AddWithValue("@id", id);
                        command.ExecuteNonQuery();
                    }
                }
                LoadMaterials();
                MessageBox.Show("Материал обновлён.");
            }
            catch (Exception ex) { MessageBox.Show("Ошибка изменения материала: " + ex.Message); }
        }

        private void DeleteMaterial_Click(object sender, EventArgs e)
        {
            if (materialsGrid.CurrentRow == null)
            {
                MessageBox.Show("Выбери материал в таблице.");
                return;
            }

            int id = Convert.ToInt32(materialsGrid.CurrentRow.Cells["MaterialID"].Value);
            if (MessageBox.Show("Удалить выбранный материал?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(
                        "DELETE FROM Materials WHERE MaterialID=@id", connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        command.ExecuteNonQuery();
                    }
                }
                materialNameBox.Clear();
                materialQuantityBox.Clear();
                LoadMaterials();
                MessageBox.Show("Материал удалён.");
            }
            catch (Exception ex) { MessageBox.Show("Ошибка удаления материала: " + ex.Message); }
        }

        private void ClearFurnitureFields()
        {
            nameBox.Clear();
            descriptionBox.Clear();
            priceBox.Clear();
            quantityBox.Clear();
        }
    }
}