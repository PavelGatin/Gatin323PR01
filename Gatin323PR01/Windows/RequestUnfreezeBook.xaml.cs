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
    /// Логика взаимодействия для RequestUnfreezeBook.xaml
    /// </summary>
    public partial class RequestUnfreezeBook : Window
    {
        private int bookID;
        private int userID;
        private Core core = new Core();
        public RequestUnfreezeBook(int bookID, int userID)
        {
            InitializeComponent();
            this.bookID = bookID;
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
                string query = @"INSERT INTO RequestUnfreezeBook (userID, targetBookID, description) VALUES (@userID, @bookID, @description)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@userID", userID);
                command.Parameters.AddWithValue("@bookID", bookID);
                command.Parameters.AddWithValue("@description", BodyText.Text);
                command.ExecuteNonQuery();
                MessageBox.Show("Заявка на разморозку отправлена");
                Close();
                core.GetCatalog().Update_DG_UnfreezingBooks();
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
