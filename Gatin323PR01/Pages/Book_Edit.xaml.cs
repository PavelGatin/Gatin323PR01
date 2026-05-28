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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Gatin323PR01.Pages
{
    /// <summary>
    /// Логика взаимодействия для Book_Edit.xaml
    /// </summary>
    public partial class Book_Edit : Page
    {
        public int BookID { get; set; }
        public int AuthorID { get; set; }
        public string Book_Name { get; set; }
        public string Book_Description { get; set; }
        public int Book_GenreID { get; set; }
        public string Book_StoryText { get; set; }
        public bool isNewFile = true;
        private Core core = new Core();

        public Book_Edit(int authorID)
        {
            InitializeComponent();
            AuthorID = authorID;

            List<Genre> genres = new List<Genre>();
            string connectionString = core.GetConnectionLink();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"SELECT id, name FROM Genre";
                SqlCommand command = new SqlCommand(query, connection);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    Genre genre = new Genre(reader["name"].ToString());
                    genres.Add(genre);
                }
            }

            Genre_ComboBox.DisplayMemberPath = "Name";
            Genre_ComboBox.SelectedIndex = 0;
            Genre_ComboBox.ItemsSource = genres;
        }
        public Book_Edit(int authorID, int bookID)
        {
            InitializeComponent();
            isNewFile = false;
            AuthorID = authorID;
            BookID = bookID;

            List<Genre> genres = new List<Genre>();
            string connectionString = core.GetConnectionLink();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"SELECT id, name FROM Genre";
                SqlCommand command = new SqlCommand(query, connection);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    Genre genre = new Genre(reader["name"].ToString());
                    genres.Add(genre);
                }
            }

            Genre_ComboBox.DisplayMemberPath = "Name";
            Genre_ComboBox.SelectedIndex = 0;
            Genre_ComboBox.ItemsSource = genres;



            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"SELECT * FROM Book WHERE Book.id = @id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", BookID);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    NameBook.Text = reader["name"].ToString();
                    ShortDescription.Text = reader["description"].ToString();
                    StoryText.Text = reader["text"].ToString();
                    Genre_ComboBox.SelectedIndex = Convert.ToInt32(reader["genreID"]);
                }
            }
        }

        private void Done_Click(object sender, RoutedEventArgs e)
        {
            Book_Name = NameBook.Text;
            Book_Description = ShortDescription.Text;
            Book_StoryText = StoryText.Text;
            Book_GenreID = Genre_ComboBox.SelectedIndex;

            if(Book_Name.Length * Book_Description.Length * Book_StoryText.Length * Book_GenreID == 0)
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            string connectionString = core.GetConnectionLink();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                if(isNewFile)
                {
                    string query = @"INSERT INTO Book (name, genreID, description, cover, text, authorID, freezeStatus) 
                    VALUES (@name, @genreID, @description, @cover, @text, @authorID, @freezeStatus)";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@name", Book_Name);
                    command.Parameters.AddWithValue("@genreID", Book_GenreID);
                    command.Parameters.AddWithValue("@description", Book_Description);
                    command.Parameters.AddWithValue("@cover", "cover null");
                    command.Parameters.AddWithValue("@text", Book_StoryText);
                    command.Parameters.AddWithValue("@authorID", AuthorID);
                    command.Parameters.AddWithValue("@freezeStatus", 0);
                    command.ExecuteNonQuery();
                }
                else
                {
                    string query = @"UPDATE Book SET name = @name, 
                    genreID = @genreID, description = @description, 
                    cover = @cover, text = @text, authorID = @authorID, 
                    freezeStatus = @freezeStatus WHERE id = @id";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@id", BookID);
                    command.Parameters.AddWithValue("@name", Book_Name);
                    command.Parameters.AddWithValue("@genreID", Book_GenreID);
                    command.Parameters.AddWithValue("@description", Book_Description);
                    command.Parameters.AddWithValue("@cover", "cover null");
                    command.Parameters.AddWithValue("@text", Book_StoryText);
                    command.Parameters.AddWithValue("@authorID", AuthorID);
                    command.Parameters.AddWithValue("@freezeStatus", 0);
                    command.ExecuteNonQuery();
                }
            }
            NavigationService.GoBack();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("При переходе на предыдущую страницу, вы утратите всё, что написали. Вы точно хотите вернуться в каталог?", "Предупреждение", MessageBoxButton.OKCancel);

            switch (result)
            {
                case MessageBoxResult.OK: NavigationService.GoBack();
                    break;
                case MessageBoxResult.Cancel: 
                    break;
            }
        }
    }
}
