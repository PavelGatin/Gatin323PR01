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
using System.Windows.Shapes;

namespace Gatin323PR01.Windows
{
    /// <summary>
    /// Логика взаимодействия для RequestAuthor.xaml
    /// </summary>
    public partial class RequestAuthor : Window
    {
        private int userID;
        private Core core = new Core();
        public RequestAuthor(int userID, int roleID)
        {
            InitializeComponent();
            this.userID = userID;
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            if(BodyText.Text.Length == 0)
            {
                return;
            }

            string connectionString = core.GetConnectionLink();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"INSERT INTO RequestRole (userID, targetRoleID, description) VALUES (@userID, @roleID, @description)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@userID", userID);
                command.Parameters.AddWithValue("@roleID", 2);
                command.Parameters.AddWithValue("@description", BodyText.Text);
                command.ExecuteNonQuery();
                Close();
            }
        }

        private void BodyText_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(BodyText.Text))
            {
                BodyTextShadow.Visibility = Visibility.Visible;
            }
            else
            {
                BodyTextShadow.Visibility = Visibility.Hidden;
            }
        }
    }
}
