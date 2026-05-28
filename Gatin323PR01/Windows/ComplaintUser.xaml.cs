using System;
using System.Collections.Generic;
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
    /// <summary>
    /// Логика взаимодействия для ComplaintUser.xaml
    /// </summary>
    public partial class ComplaintUser : Window
    {
        private int userID;
        private int targetUserID;
        private Core core = new Core();
        public ComplaintUser(int userID, int targetUserID)
        {
            InitializeComponent();
            this.userID = userID;
            this.targetUserID = targetUserID;
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            string reviewText = BodyText.Text;

            string connectionString = core.GetConnectionLink();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"INSERT INTO ComplaintUser (userID, targetUserID, reason, description) VALUES (@userID, @targetUserID, @reason, @description)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@userID", userID);
                command.Parameters.AddWithValue("@targetUserID", targetUserID);
                command.Parameters.AddWithValue("@reason", Reason.Text);
                command.Parameters.AddWithValue("@description", reviewText);
                command.ExecuteNonQuery();
                MessageBox.Show("Жалоба отправлена");
                Close();
            }
        }

        private void Reason_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Reason.Text))
            {
                ReasonShadow.Visibility = Visibility.Visible;
            }
            else
            {
                ReasonShadow.Visibility = Visibility.Hidden;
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
