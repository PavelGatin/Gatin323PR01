using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Gatin323PR01.Pages;

namespace Gatin323PR01
{
    /// <summary>
    /// Логика взаимодействия для register.xaml
    /// </summary>
    public partial class register : Page
    {
        private Core core = new Core();

        private int idAccount = 0;
        public bool IsCanBeRegistrated(string name, string email, string login, string password)
        {
            string connectionString = core.GetConnectionLink();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                if (name.Length * email.Length * login.Length * password.Length == 0)
                {
                    MessageBox.Show("Заполните все данные");
                    return false;
                }

                string check = "SELECT COUNT(*) FROM [User] WHERE login = @login";
                SqlCommand checkCommand = new SqlCommand(check, connection);
                checkCommand.Parameters.AddWithValue("@login", login);
                int count = (int)checkCommand.ExecuteScalar();
                if (count > 0)
                {
                    MessageBox.Show("Логин уже занят");
                    return false;
                }

                string query = "INSERT INTO [User] (name, email, login, password, roleID, freezeStatus) VALUES (@name, @email, @login, @password, @roleID, @freezeStatus)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@name", name);
                command.Parameters.AddWithValue("@email", email);
                command.Parameters.AddWithValue("@login", login);
                command.Parameters.AddWithValue("@password", password);
                command.Parameters.AddWithValue("@roleID", 1);
                command.Parameters.AddWithValue("@freezeStatus", 0);
                int rows = command.ExecuteNonQuery();
                if (rows > 0)
                {
                    string queryId = "SELECT id FROM [User] " + "WHERE login = @login AND password = @password";
                    SqlCommand commandId = new SqlCommand(queryId, connection);
                    commandId.Parameters.AddWithValue("@login", login);
                    commandId.Parameters.AddWithValue("@password", password);
                    SqlDataReader reader = commandId.ExecuteReader();
                    if(reader.Read())
                    {
                        idAccount = Convert.ToInt32(reader["id"]);
                        MessageBox.Show("Регистрация прошла успешно!");
                    }
                    return true;
                }
                else
                {
                    MessageBox.Show("Ошибка регистрации");
                }
            }

            return false;
        }



        public register()
        {
            InitializeComponent();
        }

        private string value_name;
        private string value_email;
        private string value_login;
        private string value_password;

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            value_name = name.Text;
            value_email = email.Text;
            value_login = login.Text;
            value_password = password.Text;
            bool isAccess = IsCanBeRegistrated(value_name, value_email, value_login, value_password);
            if (isAccess)
            {
                NavigationService.Navigate(new catalog(idAccount));
            }
            else
            {
                MessageBox.Show("Введенный логин или пароль не найден");
            }
        }
    }
}
