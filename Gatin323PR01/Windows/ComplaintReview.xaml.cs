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
    /// Логика взаимодействия для ComplaintReview.xaml
    /// </summary>
    public partial class ComplaintReview : Window
    {
        private int userID;
        private int targetReviewID;
        private Core core = new Core();
        public ComplaintReview(int userID, int targetReviewID)
        {
            InitializeComponent();
            this.userID = userID;
            this.targetReviewID = targetReviewID;
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            string reviewText = BodyText.Text;
            string connectionString = core.GetConnectionLink();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = @"INSERT INTO ComplaintReview (userID, targetReviewID, reason, description) VALUES (@userID, @targetReviewID, @reason, @description)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@userID", userID);
                command.Parameters.AddWithValue("@targetReviewID", targetReviewID);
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
