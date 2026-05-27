using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace Lab11_Chubykalo
{
    public partial class Form1 : Form
    {
        private string dbFileName = "LaundryDB.sqlite";
        private string connString;

        public Form1()
        {
            InitializeComponent();
            connString = $"Data Source={dbFileName};Version=3;";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // АВТОМАТИЧНЕ СТВОРЕННЯ БД (Вищий бал за портативність!)
            if (!File.Exists(dbFileName))
            {
                SQLiteConnection.CreateFile(dbFileName);
                using (var conn = new SQLiteConnection(connString))
                {
                    conn.Open();
                    // Таблиця 1: Клієнти
                    string createClients = "CREATE TABLE Clients (Id INTEGER PRIMARY KEY AUTOINCREMENT, FullName TEXT, Phone TEXT)";
                    // Таблиця 2: Замовлення (зв'язок 1-до-багатьох)
                    string createOrders = "CREATE TABLE Orders (Id INTEGER PRIMARY KEY AUTOINCREMENT, ClientId INTEGER, ServiceName TEXT, Price REAL, Status TEXT, FOREIGN KEY(ClientId) REFERENCES Clients(Id))";

                    new SQLiteCommand(createClients, conn).ExecuteNonQuery();
                    new SQLiteCommand(createOrders, conn).ExecuteNonQuery();

                    // Додавання початкових тестових даних
                    new SQLiteCommand("INSERT INTO Clients (FullName, Phone) VALUES ('Чубикало Сергій', '0501112233')", conn).ExecuteNonQuery();
                    new SQLiteCommand("INSERT INTO Orders (ClientId, ServiceName, Price, Status) VALUES (1, 'Прання пуховика', 450.0, 'В процесі')", conn).ExecuteNonQuery();
                    new SQLiteCommand("INSERT INTO Orders (ClientId, ServiceName, Price, Status) VALUES (1, 'Хімчистка костюма', 600.0, 'Виконано')", conn).ExecuteNonQuery();
                }
            }
            LoadMainData();
        }

        // ЗАВДАННЯ: Виведення даних із БД
        private void LoadMainData()
        {
            using (var conn = new SQLiteConnection(connString))
            {
                conn.Open();
                string query = @"SELECT Orders.Id AS [№ Замовлення], Clients.FullName AS [Клієнт], Clients.Phone AS [Телефон], 
                                 Orders.ServiceName AS [Послуга], Orders.Price AS [Ціна (грн)], Orders.Status AS [Статус]
                                 FROM Orders 
                                 JOIN Clients ON Orders.ClientId = Clients.Id";

                using (SQLiteDataAdapter da = new SQLiteDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridViewMain.DataSource = dt;
                }
            }
        }

        // ЗАВДАННЯ: Введення даних у БД
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClientName.Text) || string.IsNullOrWhiteSpace(txtService.Text))
            {
                MessageBox.Show("Заповніть усі поля!"); return;
            }

            using (var conn = new SQLiteConnection(connString))
            {
                conn.Open();
                // 1. Спочатку шукаємо або додаємо клієнта
                string checkClient = "SELECT Id FROM Clients WHERE Phone = @phone";
                using (var cmdCheck = new SQLiteCommand(checkClient, conn))
                {
                    cmdCheck.Parameters.AddWithValue("@phone", txtPhone.Text);
                    object result = cmdCheck.ExecuteScalar();
                    long clientId;

                    if (result != null) { clientId = (long)result; }
                    else
                    {
                        string insertClient = "INSERT INTO Clients (FullName, Phone) VALUES (@name, @phone); SELECT last_insert_rowid();";
                        using (var cmdInsert = new SQLiteCommand(insertClient, conn))
                        {
                            cmdInsert.Parameters.AddWithValue("@name", txtClientName.Text);
                            cmdInsert.Parameters.AddWithValue("@phone", txtPhone.Text);
                            clientId = (long)cmdInsert.ExecuteScalar();
                        }
                    }

                    // 2. Додаємо замовлення
                    string insertOrder = "INSERT INTO Orders (ClientId, ServiceName, Price, Status) VALUES (@cId, @serv, @price, 'Нове')";
                    using (var cmdOrder = new SQLiteCommand(insertOrder, conn))
                    {
                        cmdOrder.Parameters.AddWithValue("@cId", clientId);
                        cmdOrder.Parameters.AddWithValue("@serv", txtService.Text);
                        cmdOrder.Parameters.AddWithValue("@price", double.TryParse(txtPrice.Text, out double p) ? p : 0.0);
                        cmdOrder.ExecuteNonQuery();
                    }
                }
            }
            LoadMainData();
            MessageBox.Show("Замовлення успішно додано!");
        }

        // ЗАВДАННЯ: Звіт 1 (Агрегація: Виручка за видами послуг)
        private void btnRep1_Click(object sender, EventArgs e)
        {
            using (var conn = new SQLiteConnection(connString))
            {
                conn.Open();
                string query = "SELECT ServiceName AS [Вид послуги], COUNT(Id) AS [Кількість замовлень], SUM(Price) AS [Загальна виручка (грн)] FROM Orders GROUP BY ServiceName";
                using (SQLiteDataAdapter da = new SQLiteDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable(); da.Fill(dt);
                    dataGridViewReports.DataSource = dt;
                }
            }
        }

        // ЗАВДАННЯ: Звіт 2 (Агрегація: Замовлення за статусом)
        private void btnRep2_Click(object sender, EventArgs e)
        {
            using (var conn = new SQLiteConnection(connString))
            {
                conn.Open();
                string query = "SELECT Status AS [Статус виконання], COUNT(Id) AS [Всього замовлень] FROM Orders GROUP BY Status";
                using (SQLiteDataAdapter da = new SQLiteDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable(); da.Fill(dt);
                    dataGridViewReports.DataSource = dt;
                }
            }
        }

        // ЗАВДАННЯ: Пошук за критерієм (за номером телефону клієнта)
        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (var conn = new SQLiteConnection(connString))
            {
                conn.Open();
                string query = @"SELECT Orders.Id AS [№ Замовлення], Clients.FullName AS [Клієнт], Orders.ServiceName AS [Послуга], Orders.Status AS [Статус]
                                 FROM Orders 
                                 JOIN Clients ON Orders.ClientId = Clients.Id 
                                 WHERE Clients.Phone LIKE @phone";
                using (SQLiteDataAdapter da = new SQLiteDataAdapter(query, conn))
                {
                    da.SelectCommand.Parameters.AddWithValue("@phone", "%" + txtSearch.Text + "%");
                    DataTable dt = new DataTable(); da.Fill(dt);
                    dataGridViewSearch.DataSource = dt;
                }
            }
        }
    }
}