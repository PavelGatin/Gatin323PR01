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
    /// Логика взаимодействия для RequestUnfreezeUser.xaml
    /// </summary>
    public partial class RequestUnfreezeUser : Window
    {
        private int userID;
        private int targetUserID;
        private Core core = new Core();
        public RequestUnfreezeUser(int userID, int targetUserID)
        {
            InitializeComponent();
            this.userID = userID;
            this.targetUserID = targetUserID;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if(BodyText.Text.Length == 0)
            {
                MessageBox.Show("Введите подробности");
                return;
            }

            using (SqlConnection connection = new SqlConnection(core.GetConnectionLink()))
            {
                connection.Open();
                string query = @"INSERT INTO RequestUnfreezeUser (userID, targetUserID, description) VALUES (@userID, @userID_target, @description)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@userID", userID);
                command.Parameters.AddWithValue("@userID_target", targetUserID);
                command.Parameters.AddWithValue("@description", BodyText.Text);
                command.ExecuteNonQuery();
                MessageBox.Show("Заявка на разморозку пользователя отправлена");
                Close();
            }
        }
    }
}
