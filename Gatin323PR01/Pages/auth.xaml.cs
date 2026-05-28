using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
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

namespace Gatin323PR01.Pages
{
    /// <summary>
    /// Логика взаимодействия для auth.xaml
    /// </summary>
    public partial class auth : Page
    {
        private int idAccount = 0;
        private Core core = new Core();

        public bool IsCanBe(string login, string password)
        {
            string connectionString = core.GetConnectionLink();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM [User] " + "WHERE login = @login AND password = @password";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@login", login);
                command.Parameters.AddWithValue("@password", password);
                int count = (int)command.ExecuteScalar();
                if (count == 1)
                {
                    string queryId = "SELECT * FROM [User] " + "WHERE login = @login AND password = @password";
                    SqlCommand commandId = new SqlCommand(queryId, connection);
                    commandId.Parameters.AddWithValue("@login", login);
                    commandId.Parameters.AddWithValue("@password", password);
                    SqlDataReader reader = commandId.ExecuteReader();
                    if (reader.Read())
                    {
                        idAccount = Convert.ToInt32(reader["id"]);
                    }
                    return true;
                }else if(count > 1)
                {
                    MessageBox.Show("Ошибка: Данный аккаунт уже имеется в системе. Обратитесь к администратору");
                }
                else
                {
                    MessageBox.Show("Введенный логин или пароль неправильный");
                }
            }

            return false;
        }

        public auth()
        {
            InitializeComponent();
        }

        private string value_login;
        private string value_password;

        private void LogIn_Click(object sender, RoutedEventArgs e)
        {
            value_login = login.Text;
            value_password = password.Text;
            bool isAccess = IsCanBe(value_login, value_password);
            if (isAccess)
            {
                NavigationService.Navigate(new catalog(idAccount));
            }
            else
            {
                MessageBox.Show("Введенный логин или пароль не найден");
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new register());
        }
    }
}
