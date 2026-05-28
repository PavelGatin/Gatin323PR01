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
    /// Логика взаимодействия для ComplaintBook.xaml
    /// </summary>
    public partial class ComplaintBook : Window
    {
        private int targetBookID;
        private int userID;
        private Core core = new Core();
        public ComplaintBook(int userID, int targetBookID)
        {
            InitializeComponent();
            this.targetBookID = targetBookID;
            this.userID = userID;
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            string reasonText = Reason.Text;
            string reviewText = BodyText.Text;

            if(reasonText == "")
            {
                MessageBox.Show("Введите необходимые значения");
                return;
            }

            string connectionString = core.GetConnectionLink();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"INSERT INTO ComplaintBook (userID, targetBookID, reason, description) VALUES (@userID, @targetBookID, @reason, @description)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@userID", userID);
                command.Parameters.AddWithValue("@targetBookID", targetBookID);
                command.Parameters.AddWithValue("@reason", reasonText);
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
