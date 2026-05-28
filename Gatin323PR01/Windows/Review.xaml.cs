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

namespace Gatin323PR01
{
    /// <summary>
    /// Логика взаимодействия для Review.xaml
    /// </summary>
    public partial class Review : Window
    {
        private int bookID;
        private int userID;
        private Core core = new Core();
        public Review(int bookID, int userID)
        {
            InitializeComponent();
            this.bookID = bookID;
            this.userID = userID;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string reviewText = BodyText.Text;

            if(RatingSlider.Value == 0)
            {
                MessageBox.Show("Укажите пожалуйста вашу оценку");
                return;
            }

            string connectionString = core.GetConnectionLink();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"INSERT INTO Review (userID, bookID, description, rating, date) VALUES (@userID, @bookID, @description, @rating, @date)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@userID", userID);
                command.Parameters.AddWithValue("@bookID", bookID);
                command.Parameters.AddWithValue("@description", reviewText);
                command.Parameters.AddWithValue("@rating", Convert.ToInt32(RatingSlider.Value));
                command.Parameters.AddWithValue("@date", DateTime.Now);
                command.ExecuteNonQuery();
                MessageBox.Show("Отзыв добавлен");
                MainWindow main = (MainWindow)Application.Current.MainWindow;
                Book_Info currentPage = main.MainFrame.Content as Book_Info;
                currentPage.Update_Reviews();
                Close();
            }
        }

        private void RatingSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            int rating = Convert.ToInt32(RatingSlider.Value);
        }
    }
}
