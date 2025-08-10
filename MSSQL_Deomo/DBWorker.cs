using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Drawing;
using System.Runtime.Remoting.Contexts;
using System.Data;


internal class DBWorker
{
    private string connectionString;

    public DBWorker(string connectionString)
    {
        this.connectionString = connectionString;
    }

    // Получить список баз данных
    public DataTable GetDatabases()
    {
        DataTable dt = new DataTable();
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            string query = "SELECT name FROM sys.databases WHERE state = 0"; // Только ONLINE базы
            SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
            adapter.Fill(dt);
        }
        return dt;
    }

    // Выполнить произвольный запрос (SELECT)
    public DataTable ExecuteQuery(string query)
    {
        DataTable dt = new DataTable();
        try
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(dt);
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка выполнения запроса: " + ex.Message, ex);
        }
        return dt;
    }

    // Выполнить команду, не возвращающую данные (INSERT, UPDATE, CREATE и т.д.)
    public int ExecuteNonQuery(string commandText)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            using (SqlCommand cmd = new SqlCommand(commandText, conn))
            {
                return cmd.ExecuteNonQuery();
            }
        }
    }
}