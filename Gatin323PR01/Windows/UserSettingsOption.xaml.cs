using Gatin323PR01.Pages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Gatin323PR01.Windows
{

    public class Role
    {
        public string Name { get; set; }
        public Role(string nameLocal)
        {
            Name = nameLocal;
        }
    }
    /// <summary>
    /// Логика взаимодействия для UserSettingsOption.xaml
    /// </summary>
    public partial class UserSettingsOption : Window
    {
        private Core core;
        private int userID;
        private int Account_ID { get; set; }
        public UserSettingsOption(int userID, int AccountID)
        {
            InitializeComponent();
            core = new Core();
            this.userID = userID;
            Account_ID = AccountID;

            using (SqlConnection connection = new SqlConnection(core.GetConnectionLink()))
            {
                connection.Open();
                string query = @"SELECT id, name FROM Role";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable table = new DataTable();
                adapter.Fill(table);
                RoleComboBox.ItemsSource = table.DefaultView;
            }

            using (SqlConnection connection = new SqlConnection(core.GetConnectionLink()))
            {
                connection.Open();
                string query = @"SELECT * FROM [User] WHERE [User].id = @id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", userID);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                { 
                    RoleComboBox.SelectedValue = Convert.ToInt32(reader["roleID"]);
                }
            }
        }

        private void AcceptNewPassword_Click(object sender, RoutedEventArgs e)
        {
            //Замена пароля у пользователя
            if(NewPassword.Text.Length == 0)
            {
                return;
            }

            using (SqlConnection connection = new SqlConnection(core.GetConnectionLink()))
            {
                connection.Open();
                string query = @"UPDATE [User] SET password = @password WHERE id = @id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", userID);
                command.Parameters.AddWithValue("@password", NewPassword.Text);
                command.ExecuteNonQuery();
                MessageBox.Show("Пароль сменён");
                core.GetCatalog().Update_DG_Users();
            }
        }

        private void DeleteAccount_Click(object sender, RoutedEventArgs e)
        {
            //Удаление пользователя с указанным ID
            if(Account_ID == userID)
            {
                MessageBox.Show("Вы не можете удалить аккаунт, с которого сидите");
                return;
            }

            using (SqlConnection connection = new SqlConnection(core.GetConnectionLink()))
            {
                connection.Open();
                string query = @"DELETE FROM [User] WHERE id = @id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", userID);
                command.ExecuteNonQuery();
                core.GetCatalog().Update_DG_Users();
                Close();
            }
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (RoleComboBox.SelectedValue == null)
                return;

            using (SqlConnection connection = new SqlConnection(core.GetConnectionLink()))
            {
                connection.Open();
                string query = @"UPDATE [User] SET roleID = @roleID WHERE id = @id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", userID);
                command.Parameters.AddWithValue("@roleID", Convert.ToInt32(RoleComboBox.SelectedValue));
                command.ExecuteNonQuery();
                core.GetCatalog().Update_DG_Users();
            }
        }

        private void NewPassword_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NewPassword.Text))
            {
                PasswordShadow.Visibility = Visibility.Visible;
            }
            else
            {
                PasswordShadow.Visibility = Visibility.Hidden;
            }
        }
    }
}
