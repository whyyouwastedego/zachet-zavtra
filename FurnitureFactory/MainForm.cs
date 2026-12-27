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

        private DataGridView orderDetailsGrid;
        private ComboBox detailOrderBox, detailFurnitureBox;
        private TextBox detailQuantityBox, detailPriceBox;

        private DataGridView deliveriesGrid;
        private ComboBox deliveryOrderBox, deliveryStatusBox;
        private TextBox deliveryAddressBox, deliveryCostBox;
        private DateTimePicker deliveryDatePicker;
        private CheckBox noDeliveryDateCheckBox;

#if EXAM_FEATURES
        // Admin редактирует данные; User может только просматривать.
        private readonly bool isAdmin;

        public MainForm(string role)
#else
        public MainForm()
#endif
        {
#if EXAM_FEATURES
            isAdmin = role == "Admin";
#endif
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
            TabPage orderDetailsTab = new TabPage("Состав заказов");
            TabPage deliveriesTab = new TabPage("Доставка");

            BuildFurnitureTab(furnitureTab);
            BuildMaterialsTab(materialsTab);
            BuildCustomersTab(customersTab);
            BuildOrdersTab(ordersTab);
            BuildOrderDetailsTab(orderDetailsTab);
            BuildDeliveriesTab(deliveriesTab);

            tabs.TabPages.Add(furnitureTab);
            tabs.TabPages.Add(materialsTab);
            tabs.TabPages.Add(customersTab);
            tabs.TabPages.Add(ordersTab);
            tabs.TabPages.Add(orderDetailsTab);
            tabs.TabPages.Add(deliveriesTab);
#if EXAM_FEATURES
            // Все таблицы уже ReadOnly; блокируем кнопки изменения для User.
            if (!isAdmin)
            {
                foreach (TabPage tab in tabs.TabPages)
                    foreach (Control control in tab.Controls)
                        if (control is Button && control.Text != "Обновить")
                            control.Enabled = false;
            }
#endif
            Controls.Add(tabs);

            LoadFurniture();
            LoadFurnitureForComboBox();
            LoadMaterials();
            LoadCustomers();
            LoadCustomersForOrders();
            LoadOrders();
            LoadOrdersForDetails();
            LoadFurnitureForDetails();
            LoadOrderDetails();
            LoadOrdersForDeliveries();
            LoadDeliveries();
        }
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
        private void BuildOrderDetailsTab(TabPage tab)
        {
            Label title = new Label
            {
                Text = "Состав заказов",
                Left = 20, Top = 15, Width = 450, Height = 35,
                Font = new Font("Arial", 18, FontStyle.Bold)
            };

            orderDetailsGrid = new DataGridView
            {
                Left = 20, Top = 60, Width = 880, Height = 300,
                ReadOnly = true, AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            orderDetailsGrid.SelectionChanged += OrderDetailsGrid_SelectionChanged;
            orderDetailsGrid.SelectionChanged += OrderDetailsGrid_SelectionChanged;

            detailOrderBox = new ComboBox
            {
                Left = 125, Top = 377, Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            detailFurnitureBox = new ComboBox
            {
                Left = 555, Top = 377, Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            detailFurnitureBox.SelectedIndexChanged += DetailFurnitureBox_SelectedIndexChanged;

            detailQuantityBox = new TextBox { Left = 125, Top = 415, Width = 150 };
            detailPriceBox = new TextBox { Left = 555, Top = 415, Width = 150, ReadOnly = true };

            tab.Controls.AddRange(new Control[]
            {
                title, orderDetailsGrid,
                new Label { Text = "Номер заказа", Left = 20, Top = 380, Width = 100 },
                detailOrderBox,
                new Label { Text = "Мебель", Left = 450, Top = 380, Width = 100 },
                detailFurnitureBox,
                new Label { Text = "Количество", Left = 20, Top = 418, Width = 100 },
                detailQuantityBox,
                new Label { Text = "Цена за штуку", Left = 450, Top = 418, Width = 100 },
                detailPriceBox
            });

            Button addButton = new Button { Text = "Добавить", Left = 20, Top = 465, Width = 120 };
            addButton.Click += AddOrderDetail_Click;
            Button editButton = new Button { Text = "Изменить", Left = 150, Top = 465, Width = 120 };
            editButton.Click += EditOrderDetail_Click;
            Button deleteButton = new Button { Text = "Удалить", Left = 280, Top = 465, Width = 120 };
            deleteButton.Click += DeleteOrderDetail_Click;
            Button refreshButton = new Button { Text = "Обновить", Left = 410, Top = 465, Width = 120 };
            refreshButton.Click += (sender, e) =>
            {
                LoadOrdersForDetails();
                LoadFurnitureForDetails();
                LoadOrderDetails();
            };

            tab.Controls.AddRange(new Control[] { addButton, editButton, deleteButton, refreshButton });
        }
        private void LoadOrdersForDetails()
        {
            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(
                        "SELECT OrderID, 'Заказ №' + CAST(OrderID AS NVARCHAR(10)) AS OrderTitle FROM Orders ORDER BY OrderID DESC",
                        connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    detailOrderBox.DataSource = table;
                    detailOrderBox.DisplayMember = "OrderTitle";
                    detailOrderBox.ValueMember = "OrderID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить список заказов: " + ex.Message);
            }
        }
        private void LoadFurnitureForDetails()
        {
            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(
                        "SELECT FurnitureID, FurnitureName FROM Furniture ORDER BY FurnitureName", connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    detailFurnitureBox.DataSource = table;
                    detailFurnitureBox.DisplayMember = "FurnitureName";
                    detailFurnitureBox.ValueMember = "FurnitureID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить мебель для заказа: " + ex.Message);
            }
        }

        private void LoadOrderDetails()
        {
            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    string query = @"SELECT OrderDetails.OrderDetailID, OrderDetails.OrderID,
                        OrderDetails.FurnitureID, Furniture.FurnitureName,
                        OrderDetails.Quantity, OrderDetails.Price,
                        OrderDetails.Quantity * OrderDetails.Price AS TotalPrice
                        FROM OrderDetails
                        INNER JOIN Furniture ON OrderDetails.FurnitureID = Furniture.FurnitureID
                        ORDER BY OrderDetails.OrderID DESC";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    orderDetailsGrid.DataSource = table;

                    orderDetailsGrid.Columns["OrderDetailID"].HeaderText = "Код";
                    orderDetailsGrid.Columns["OrderID"].HeaderText = "Заказ";
                    orderDetailsGrid.Columns["FurnitureID"].Visible = false;
                    orderDetailsGrid.Columns["FurnitureName"].HeaderText = "Мебель";
                    orderDetailsGrid.Columns["Quantity"].HeaderText = "Количество";
                    orderDetailsGrid.Columns["Price"].HeaderText = "Цена за штуку";
                    orderDetailsGrid.Columns["TotalPrice"].HeaderText = "Сумма";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить состав заказов: " + ex.Message);
            }
        }
        private void DetailFurnitureBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (detailFurnitureBox.SelectedValue == null ||
                !(detailFurnitureBox.SelectedValue is int)) return;

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(
                        "SELECT Price FROM Furniture WHERE FurnitureID=@id", connection))
                    {
                        command.Parameters.AddWithValue("@id", Convert.ToInt32(detailFurnitureBox.SelectedValue));
                        object result = command.ExecuteScalar();
                        if (result != null)
                            detailPriceBox.Text = Convert.ToDecimal(result).ToString("0.00");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось получить цену мебели: " + ex.Message);
            }
        }

        private void OrderDetailsGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (orderDetailsGrid.CurrentRow == null || orderDetailsGrid.CurrentRow.IsNewRow) return;

            detailOrderBox.SelectedValue = Convert.ToInt32(
                orderDetailsGrid.CurrentRow.Cells["OrderID"].Value);
            detailFurnitureBox.SelectedValue = Convert.ToInt32(
                orderDetailsGrid.CurrentRow.Cells["FurnitureID"].Value);
            detailQuantityBox.Text = Convert.ToString(
                orderDetailsGrid.CurrentRow.Cells["Quantity"].Value);
            detailPriceBox.Text = Convert.ToDecimal(
                orderDetailsGrid.CurrentRow.Cells["Price"].Value).ToString("0.00");
        }

        private bool CheckOrderDetailFields(out int quantity)
        {
            quantity = 0;

            if (detailOrderBox.SelectedValue == null)
            {
                MessageBox.Show("Сначала создай заказ.");
                return false;
            }

            if (detailFurnitureBox.SelectedValue == null)
            {
                MessageBox.Show("Сначала добавь мебель в каталог.");
                return false;
            }

            if (!int.TryParse(detailQuantityBox.Text, out quantity) || quantity <= 0)
            {
                MessageBox.Show("Количество должно быть целым числом больше нуля.");
                return false;
            }

            return true;
        }

        private void AddOrderDetail_Click(object sender, EventArgs e)
        {
#if EXAM_FEATURES
            if (!isAdmin) return;
#endif
            int quantity;
            if (!CheckOrderDetailFields(out quantity)) return;

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    string query = @"INSERT INTO OrderDetails (OrderID, FurnitureID, Quantity, Price)
                        SELECT @orderId, FurnitureID, @quantity, Price
                        FROM Furniture WHERE FurnitureID=@furnitureId";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@orderId", Convert.ToInt32(detailOrderBox.SelectedValue));
                        command.Parameters.AddWithValue("@furnitureId", Convert.ToInt32(detailFurnitureBox.SelectedValue));
                        command.Parameters.AddWithValue("@quantity", quantity);

                        if (command.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show("Не удалось добавить позицию. Проверь выбранную мебель.");
                            return;
                        }
                    }
                }

                LoadOrderDetails();
                MessageBox.Show("Мебель добавлена в заказ.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления позиции заказа: " + ex.Message);
            }
        }

        private void EditOrderDetail_Click(object sender, EventArgs e)
        {
#if EXAM_FEATURES
            if (!isAdmin) return;
#endif
            if (orderDetailsGrid.CurrentRow == null)
            {
                MessageBox.Show("Выбери позицию заказа в таблице.");
                return;
            }

            int quantity;
            if (!CheckOrderDetailFields(out quantity)) return;

            int id = Convert.ToInt32(orderDetailsGrid.CurrentRow.Cells["OrderDetailID"].Value);

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    string query = @"UPDATE OrderDetails
                        SET OrderID=@orderId, FurnitureID=@furnitureId, Quantity=@quantity,
                            Price=(SELECT Price FROM Furniture WHERE FurnitureID=@furnitureId)
                        WHERE OrderDetailID=@id";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@orderId", Convert.ToInt32(detailOrderBox.SelectedValue));
                        command.Parameters.AddWithValue("@furnitureId", Convert.ToInt32(detailFurnitureBox.SelectedValue));
                        command.Parameters.AddWithValue("@quantity", quantity);
                        command.Parameters.AddWithValue("@id", id);
                        command.ExecuteNonQuery();
                    }
                }

                LoadOrderDetails();
                MessageBox.Show("Позиция заказа обновлена.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения позиции заказа: " + ex.Message);
            }
        }

        private void DeleteOrderDetail_Click(object sender, EventArgs e)
        {
#if EXAM_FEATURES
            if (!isAdmin) return;
#endif
            if (orderDetailsGrid.CurrentRow == null)
            {
                MessageBox.Show("Выбери позицию заказа в таблице.");
                return;
            }

            int id = Convert.ToInt32(orderDetailsGrid.CurrentRow.Cells["OrderDetailID"].Value);
            if (MessageBox.Show("Удалить выбранную позицию из заказа?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(
                        "DELETE FROM OrderDetails WHERE OrderDetailID=@id", connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        command.ExecuteNonQuery();
                    }
                }

                LoadOrderDetails();
                MessageBox.Show("Позиция удалена из заказа.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления позиции: " + ex.Message);
            }
        }
        private void BuildDeliveriesTab(TabPage tab)
        {
            Label title = new Label
            {
                Text = "Доставка заказов",
                Left = 20, Top = 15, Width = 450, Height = 35,
                Font = new Font("Arial", 18, FontStyle.Bold)
            };

            deliveriesGrid = new DataGridView
            {
                Left = 20, Top = 60, Width = 880, Height = 270,
                ReadOnly = true, AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            deliveriesGrid.SelectionChanged += DeliveriesGrid_SelectionChanged;

            deliveryOrderBox = new ComboBox
            {
                Left = 125, Top = 345, Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            deliveryAddressBox = new TextBox { Left = 555, Top = 345, Width = 300 };
            deliveryDatePicker = new DateTimePicker
            {
                Left = 125, Top = 385, Width = 250,
                Format = DateTimePickerFormat.Short
            };
            noDeliveryDateCheckBox = new CheckBox
            {
                Text = "Дата пока неизвестна",
                Left = 390, Top = 388, Width = 160
            };
            noDeliveryDateCheckBox.CheckedChanged += (sender, e) =>
                deliveryDatePicker.Enabled = !noDeliveryDateCheckBox.Checked;

            deliveryStatusBox = new ComboBox
            {
                Left = 555, Top = 385, Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            deliveryStatusBox.Items.AddRange(new object[]
            {
                "Ожидает отправки", "В пути", "Доставлено", "Отменено"
            });
            deliveryStatusBox.SelectedIndex = 0;

            deliveryCostBox = new TextBox { Left = 125, Top = 425, Width = 250 };

            tab.Controls.AddRange(new Control[]
            {
                title, deliveriesGrid,
                new Label { Text = "Номер заказа", Left = 20, Top = 348, Width = 100 },
                deliveryOrderBox,
                new Label { Text = "Адрес", Left = 450, Top = 348, Width = 100 },
                deliveryAddressBox,
                new Label { Text = "Дата доставки", Left = 20, Top = 388, Width = 100 },
                deliveryDatePicker,
                noDeliveryDateCheckBox,
                new Label { Text = "Статус", Left = 450, Top = 388, Width = 100 },
                deliveryStatusBox,
                new Label { Text = "Стоимость", Left = 20, Top = 428, Width = 100 },
                deliveryCostBox
            });

            Button addButton = new Button { Text = "Добавить", Left = 20, Top = 475, Width = 120 };
            addButton.Click += AddDelivery_Click;
            Button editButton = new Button { Text = "Изменить", Left = 150, Top = 475, Width = 120 };
            editButton.Click += EditDelivery_Click;
            Button deleteButton = new Button { Text = "Удалить", Left = 280, Top = 475, Width = 120 };
            deleteButton.Click += DeleteDelivery_Click;
            Button refreshButton = new Button { Text = "Обновить", Left = 410, Top = 475, Width = 120 };
            refreshButton.Click += (sender, e) =>
            {
                LoadOrdersForDeliveries();
                LoadDeliveries();
            };

            tab.Controls.AddRange(new Control[] { addButton, editButton, deleteButton, refreshButton });
        }

        private void LoadOrdersForDeliveries()
        {
            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    string query = @"SELECT Orders.OrderID,
                        'Заказ №' + CAST(Orders.OrderID AS NVARCHAR(10)) + ' - ' + Customers.FullName AS OrderTitle
                        FROM Orders
                        INNER JOIN Customers ON Orders.CustomerID = Customers.CustomerID
                        ORDER BY Orders.OrderID DESC";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    deliveryOrderBox.DataSource = table;
                    deliveryOrderBox.DisplayMember = "OrderTitle";
                    deliveryOrderBox.ValueMember = "OrderID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить заказы для доставки: " + ex.Message);
            }
        }

        private void LoadDeliveries()
        {
            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    string query = @"SELECT Deliveries.DeliveryID, Deliveries.OrderID,
                        Customers.FullName, Deliveries.DeliveryAddress, Deliveries.DeliveryDate,
                        Deliveries.DeliveryStatus, Deliveries.DeliveryCost
                        FROM Deliveries
                        INNER JOIN Orders ON Deliveries.OrderID = Orders.OrderID
                        INNER JOIN Customers ON Orders.CustomerID = Customers.CustomerID
                        ORDER BY Deliveries.DeliveryID DESC";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    deliveriesGrid.DataSource = table;

                    deliveriesGrid.Columns["DeliveryID"].HeaderText = "Код";
                    deliveriesGrid.Columns["OrderID"].HeaderText = "Заказ";
                    deliveriesGrid.Columns["FullName"].HeaderText = "Покупатель";
                    deliveriesGrid.Columns["DeliveryAddress"].HeaderText = "Адрес";
                    deliveriesGrid.Columns["DeliveryDate"].HeaderText = "Дата доставки";
                    deliveriesGrid.Columns["DeliveryStatus"].HeaderText = "Статус";
                    deliveriesGrid.Columns["DeliveryCost"].HeaderText = "Стоимость";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить доставки: " + ex.Message);
            }
        }

        private void DeliveriesGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (deliveriesGrid.CurrentRow == null || deliveriesGrid.CurrentRow.IsNewRow) return;

            deliveryOrderBox.SelectedValue = Convert.ToInt32(
                deliveriesGrid.CurrentRow.Cells["OrderID"].Value);
            deliveryAddressBox.Text = Convert.ToString(
                deliveriesGrid.CurrentRow.Cells["DeliveryAddress"].Value);
            deliveryStatusBox.SelectedItem = Convert.ToString(
                deliveriesGrid.CurrentRow.Cells["DeliveryStatus"].Value);
            deliveryCostBox.Text = Convert.ToString(
                deliveriesGrid.CurrentRow.Cells["DeliveryCost"].Value);

            object dateValue = deliveriesGrid.CurrentRow.Cells["DeliveryDate"].Value;
            if (dateValue == DBNull.Value)
            {
                noDeliveryDateCheckBox.Checked = true;
                deliveryDatePicker.Value = DateTime.Today;
            }
            else
            {
                noDeliveryDateCheckBox.Checked = false;
                deliveryDatePicker.Value = Convert.ToDateTime(dateValue);
            }
        }

        private bool CheckDeliveryFields(out decimal cost)
        {
            cost = 0;

            if (deliveryOrderBox.SelectedValue == null)
            {
                MessageBox.Show("Сначала создай заказ.");
                return false;
            }

            if (deliveryAddressBox.Text.Trim() == "")
            {
                MessageBox.Show("Введи адрес доставки.");
                return false;
            }

            if (deliveryStatusBox.SelectedItem == null)
            {
                MessageBox.Show("Выбери статус доставки.");
                return false;
            }

            if (!decimal.TryParse(deliveryCostBox.Text, out cost) || cost < 0)
            {
                MessageBox.Show("Введи правильную стоимость доставки.");
                return false;
            }

            return true;
        }

        private void AddDelivery_Click(object sender, EventArgs e)
        {
#if EXAM_FEATURES
            if (!isAdmin) return;
#endif
            decimal cost;
            if (!CheckDeliveryFields(out cost)) return;

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    string query = @"INSERT INTO Deliveries
                        (OrderID, DeliveryAddress, DeliveryDate, DeliveryStatus, DeliveryCost)
                        VALUES (@orderId, @address, @date, @status, @cost)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@orderId", Convert.ToInt32(deliveryOrderBox.SelectedValue));
                        command.Parameters.AddWithValue("@address", deliveryAddressBox.Text.Trim());
                        command.Parameters.Add("@date", SqlDbType.Date).Value =
                            noDeliveryDateCheckBox.Checked ? (object)DBNull.Value : deliveryDatePicker.Value.Date;
                        command.Parameters.AddWithValue("@status", deliveryStatusBox.SelectedItem.ToString());
                        command.Parameters.AddWithValue("@cost", cost);
                        command.ExecuteNonQuery();
                    }
                }

                LoadDeliveries();
                MessageBox.Show("Доставка добавлена.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления доставки. Возможно, для этого заказа доставка уже создана.\\n" + ex.Message);
            }
        }

        private void EditDelivery_Click(object sender, EventArgs e)
        {
#if EXAM_FEATURES
            if (!isAdmin) return;
#endif
            if (deliveriesGrid.CurrentRow == null)
            {
                MessageBox.Show("Выбери доставку в таблице.");
                return;
            }

            decimal cost;
            if (!CheckDeliveryFields(out cost)) return;

            int id = Convert.ToInt32(deliveriesGrid.CurrentRow.Cells["DeliveryID"].Value);

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    string query = @"UPDATE Deliveries SET OrderID=@orderId,
                        DeliveryAddress=@address, DeliveryDate=@date,
                        DeliveryStatus=@status, DeliveryCost=@cost
                        WHERE DeliveryID=@id";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@orderId", Convert.ToInt32(deliveryOrderBox.SelectedValue));
                        command.Parameters.AddWithValue("@address", deliveryAddressBox.Text.Trim());
                        command.Parameters.Add("@date", SqlDbType.Date).Value =
                            noDeliveryDateCheckBox.Checked ? (object)DBNull.Value : deliveryDatePicker.Value.Date;
                        command.Parameters.AddWithValue("@status", deliveryStatusBox.SelectedItem.ToString());
                        command.Parameters.AddWithValue("@cost", cost);
                        command.Parameters.AddWithValue("@id", id);
                        command.ExecuteNonQuery();
                    }
                }

                LoadDeliveries();
                MessageBox.Show("Данные доставки обновлены.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения доставки: " + ex.Message);
            }
        }

        private void DeleteDelivery_Click(object sender, EventArgs e)
        {
#if EXAM_FEATURES
            if (!isAdmin) return;
#endif
            if (deliveriesGrid.CurrentRow == null)
            {
                MessageBox.Show("Выбери доставку в таблице.");
                return;
            }

            int id = Convert.ToInt32(deliveriesGrid.CurrentRow.Cells["DeliveryID"].Value);
            if (MessageBox.Show("Удалить выбранную доставку?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(
                        "DELETE FROM Deliveries WHERE DeliveryID=@id", connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        command.ExecuteNonQuery();
                    }
                }

                LoadDeliveries();
                MessageBox.Show("Доставка удалена.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления доставки: " + ex.Message);
            }
        }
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
#if EXAM_FEATURES
            if (!isAdmin) return;
#endif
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
#if EXAM_FEATURES
            if (!isAdmin) return;
#endif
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
#if EXAM_FEATURES
            if (!isAdmin) return;
#endif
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
#if EXAM_FEATURES
            if (!isAdmin) return;
#endif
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
#if EXAM_FEATURES
            if (!isAdmin) return;
#endif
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
#if EXAM_FEATURES
            if (!isAdmin) return;
#endif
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
#if EXAM_FEATURES
            if (!isAdmin) return;
#endif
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
#if EXAM_FEATURES
            if (!isAdmin) return;
#endif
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
#if EXAM_FEATURES
            if (!isAdmin) return;
#endif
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
#if EXAM_FEATURES
            if (!isAdmin) return;
#endif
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
#if EXAM_FEATURES
            if (!isAdmin) return;
#endif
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
#if EXAM_FEATURES
            if (!isAdmin) return;
#endif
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