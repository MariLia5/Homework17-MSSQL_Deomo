using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MSSQL_Deomo
{
    public partial class Form1 : Form
    {
        private DBWorker dbWorker;
    private string currentConnectionString = string.Empty;

    public Form1()
    {
        InitializeComponent();
        InitializeControls();
    }

    private void InitializeControls()
    {
        this.Text = "SQL Query Explorer";
        this.Size = new System.Drawing.Size(800, 600);

        Label lblConn = new Label() { Text = "Строка подключения:", Location = new Point(10, 10), Width = 150 };
        TextBox txtConn = new TextBox() { Name = "txtConn", Location = new Point(10, 35), Width = 600, Text = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;" };
        Button btnConnect = new Button() { Text = "Подключиться", Location = new Point(620, 32) };

        Label lblDB = new Label() { Text = "База данных:", Location = new Point(10, 70), Width = 150 };
        ComboBox cmbDatabases = new ComboBox() { Name = "cmbDatabases", Location = new Point(10, 95), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

        Label lblQuery = new Label() { Text = "SQL-запрос:", Location = new Point(10, 130), Width = 150 };
        TextBox txtQuery = new TextBox()
        {
            Name = "txtQuery",
            Location = new Point(10, 155),
            Width = 760,
            Height = 100,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Text = "SELECT TOP 10 * FROM sys.tables"
        };

        Button btnExecute = new Button() { Text = "Выполнить", Location = new Point(10, 270) };
        DataGridView dgvResult = new DataGridView()
        {
            Name = "dgvResult",
            Location = new Point(10, 310),
            Width = 760,
            Height = 200,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        // Добавляем элементы на форму
        this.Controls.Add(lblConn);
        this.Controls.Add(txtConn);
        this.Controls.Add(btnConnect);
        this.Controls.Add(lblDB);
        this.Controls.Add(cmbDatabases);
        this.Controls.Add(lblQuery);
        this.Controls.Add(txtQuery);
        this.Controls.Add(btnExecute);
        this.Controls.Add(dgvResult);

        // Обработчики событий
        btnConnect.Click += (s, e) =>
        {
            currentConnectionString = txtConn.Text.Trim();
            if (string.IsNullOrEmpty(currentConnectionString))
            {
                MessageBox.Show("Введите строку подключения.");
                return;
            }

            try
            {
                dbWorker = new DBWorker(currentConnectionString);
                var databases = dbWorker.GetDatabases();
                cmbDatabases.DataSource = databases;
                cmbDatabases.DisplayMember = "name";
                MessageBox.Show("Подключение успешно. Загружены базы данных.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения: " + ex.Message);
            }
        };

        cmbDatabases.SelectedIndexChanged += (s, e) =>
        {
            if (cmbDatabases.SelectedValue != null)
            {
                string dbName = cmbDatabases.Text;
                // Обновляем строку подключения с выбранной БД
                var builder = new SqlConnectionStringBuilder(currentConnectionString)
                {
                    InitialCatalog = dbName
                };
                dbWorker = new DBWorker(builder.ConnectionString);
            }
        };

        btnExecute.Click += (s, e) =>
        {
            string query = txtQuery.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                MessageBox.Show("Введите SQL-запрос.");
                return;
            }

            try
            {
                DataTable result = dbWorker.ExecuteQuery(query);
                dgvResult.DataSource = result;
                MessageBox.Show($"Запрос выполнен. Найдено записей: {result.Rows.Count}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        };
    }
}
}
