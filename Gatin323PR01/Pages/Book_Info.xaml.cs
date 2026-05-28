using Gatin323PR01.Pages;
using Gatin323PR01.Windows;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Net;
using System.Security.Principal;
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
using System.Xml.Linq;

namespace Gatin323PR01
{
    /// <summary>
    /// Логика взаимодействия для Book_Info.xaml
    /// </summary>
    /// 

    public class Category
    {
        public int id { get; set; }
        public string name { get; set; }
    }

    public partial class Book_Info : Page
    {

        public string Genre {  get; set; }
        public string Author { get; set; }
        public string StoryText { get; set; }
        public string NameBook { get; set; }
        public string Description { get; set; }
        public int Id { get; set; }
        public int IdUser { get; set; }
        public int IdAuthor { get; set; }

        private Core core = new Core();

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Update_Reviews();
        }

        public Book_Info(int idBook, int idUser)
        {
            InitializeComponent();
            IdUser = idUser;

            string connectionString = core.GetConnectionLink();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"SELECT B.*, B.authorID AS AuthorID, U.name AS Username, G.name AS GenreName FROM [Book] B 
                JOIN [User] U ON U.id = B.authorID
                JOIN Genre G ON G.id = B.genreID WHERE B.id = @id";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", idBook);
                using (SqlDataReader reader = command.ExecuteReader())
                {

                    if (reader.Read())
                    {
                        Genre = reader["GenreName"].ToString();
                        Author = reader["Username"].ToString();
                        StoryText = reader["text"].ToString();
                        NameBook = reader["name"].ToString();
                        Description = reader["description"].ToString();
                        IdAuthor = Convert.ToInt32(reader["AuthorID"]);
                        Id = idBook;

                        this.DataContext = null;
                        this.DataContext = this;
                    }
                }

                string queryToFill = @"SELECT 
                [Review].id,
                [Review].bookID AS BookID, 
                [User].name AS UserName, 
                [Review].rating AS Rating, 
                Review.description AS Description, 
                Review.date AS Date 
                FROM Review 
                JOIN [User] ON [Review].userID = [User].id 
                WHERE [Review].bookID = @id 
                AND NOT EXISTS (SELECT 1 FROM [FrozenReview] f WHERE f.reviewID = [Review].id)";
                SqlCommand commandForFillReview = new SqlCommand(queryToFill, connection);
                commandForFillReview.Parameters.AddWithValue("@id", Id);
                SqlDataAdapter adapter = new SqlDataAdapter(commandForFillReview);
                DataTable table = new DataTable();
                adapter.Fill(table);
                Reviews.ItemsSource = table.DefaultView;




                FrozenBook.IsEnabled = false;
                string queryUser = @"SELECT * FROM [User] WHERE id = @id";
                SqlCommand commandUser = new SqlCommand(queryUser, connection);
                commandUser.Parameters.AddWithValue("@id", idUser);
                using (SqlDataReader reader = commandUser.ExecuteReader())
                {
                    if(reader.Read())
                    {
                        if (Convert.ToInt32(reader["roleID"]) == 3)
                        {
                            FrozenBook.IsEnabled = true;
                        }
                    }
                }

                string queryCheck = "SELECT COUNT(*) FROM [ReadingList] WHERE userID = @userID AND bookID = @bookID";
                SqlCommand commandCheck = new SqlCommand(queryCheck, connection);
                commandCheck.Parameters.AddWithValue("@userID", IdUser);
                commandCheck.Parameters.AddWithValue("@bookID", Id);
                int count = (int)commandCheck.ExecuteScalar();
                if (count > 0)
                {
                    string queryCheckSecond = "SELECT * FROM [ReadingList] WHERE userID = @userID AND bookID = @bookID";
                    SqlCommand commandCheckSecond = new SqlCommand(queryCheckSecond, connection);
                    commandCheckSecond.Parameters.AddWithValue("@userID", IdUser);
                    commandCheckSecond.Parameters.AddWithValue("@bookID", Id);
                    SqlDataReader reader = commandCheckSecond.ExecuteReader();
                    if(reader.Read())
                    {
                        ComboBox_ReadingList.SelectedValue = reader["categoryID"];
                    }
                }
                else
                {
                    ComboBox_ReadingList.SelectedValue = 5;
                }
            }



            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = @"SELECT id, name FROM Category";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable table = new DataTable();
                adapter.Fill(table);
                ComboBox_ReadingList.ItemsSource = table.DefaultView;
            }
        }

        public void Update_Reviews()
        {
            using (SqlConnection connection = new SqlConnection(core.GetConnectionLink()))
            {
                connection.Open();

                string queryToFill = @"SELECT 
                [Review].id AS ReviewID,
                [Review].bookID AS BookID, 
                [User].name AS UserName, 
                [Review].rating AS Rating, 
                Review.description AS Description, 
                Review.date AS Date 
                FROM Review 
                JOIN [User] ON [Review].userID = [User].id 
                WHERE [Review].bookID = @id 
                AND NOT EXISTS (SELECT 1 FROM [FrozenReview] f WHERE f.reviewID = [Review].id)";
                SqlCommand commandForFillReview = new SqlCommand(queryToFill, connection);
                commandForFillReview.Parameters.AddWithValue("@id", Id);
                SqlDataAdapter adapter = new SqlDataAdapter(commandForFillReview);
                DataTable table = new DataTable();
                adapter.Fill(table);
                Reviews.ItemsSource = table.DefaultView;
            }
        }

        private void Report_Book_Click(object sender, RoutedEventArgs e)
        {
            ComplaintBook window = new ComplaintBook(IdUser, Id);
            window.Show();
        }

        private void Report_Author_Click(object sender, RoutedEventArgs e)
        {
            ComplaintUser window = new ComplaintUser(IdUser, IdAuthor);
            window.Show();
        }

        private void Create_Review_Click(object sender, RoutedEventArgs e)
        {
            Review window = new Review(Id, IdUser);
            window.Show();
        }

        private void Report_Review_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            DataRowView row = button.DataContext as DataRowView;
            int bookID = Convert.ToInt32(row["ReviewID"]);

            ComplaintReview window = new ComplaintReview(IdUser, bookID);
            window.Show();
        }

        private void FrozenBook_Click(object sender, RoutedEventArgs e)
        {
            FreezeBook window = new FreezeBook(Id);
            window.Show();
        }

        private void BackToCatalog_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void ComboBox_ReadingList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(core.GetConnectionLink()))
            {
                connection.Open();

                string queryCheck = "SELECT COUNT(*) FROM [ReadingList] WHERE userID = @userID AND bookID = @bookID";
                SqlCommand commandCheck = new SqlCommand(queryCheck, connection);
                commandCheck.Parameters.AddWithValue("@userID", IdUser);
                commandCheck.Parameters.AddWithValue("@bookID", Id);
                int count = (int)commandCheck.ExecuteScalar();
                if (count > 0)
                {
                    //Update
                    string query = @"UPDATE ReadingList SET categoryID = @categoryID WHERE userID = @userID AND bookID = @bookID";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@userID", IdUser);
                    command.Parameters.AddWithValue("@bookID", Id);
                    command.Parameters.AddWithValue("@categoryID", ComboBox_ReadingList.SelectedValue);
                    command.ExecuteNonQuery();
                }
                else
                {
                    //Insert
                    string query = @"INSERT INTO ReadingList (userID, bookID, categoryID) 
                    VALUES (@userID, @bookID, @categoryID)";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@userID", IdUser);
                    command.Parameters.AddWithValue("@bookID", Id);
                    command.Parameters.AddWithValue("@categoryID", ComboBox_ReadingList.SelectedValue);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
