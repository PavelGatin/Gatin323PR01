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
    /// Логика взаимодействия для FreezeBook.xaml
    /// </summary>
    public partial class FreezeBook : Window
    {
        private int bookID;
        private Core core = new Core();
        public FreezeBook(int bookID)
        {
            InitializeComponent();
            this.bookID = bookID;
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            if(Reason.Text.Length == 0)
            {
                MessageBox.Show("Введите причину заморозки книги");
                return;
            }

            string connectionString = core.GetConnectionLink();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = @"INSERT INTO [FrozenBook] (bookID, reason) VALUES (@bookID, @reason)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@bookID", bookID);
                command.Parameters.AddWithValue("@reason", Reason.Text);
                command.ExecuteNonQuery();
                Close();
            }
            MessageBox.Show("Книга заморожена");
            Close();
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
