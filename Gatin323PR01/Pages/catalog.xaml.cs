using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

using System.Data.SqlClient;
using System.Security.Principal;
using System.Data;
using Gatin323PR01.Windows;
using System.Xml.Linq;
using System.Security.RightsManagement;
using System.Net;
using System.Xml;

namespace Gatin323PR01.Pages
{
    /// <summary>
    /// Логика взаимодействия для catalog.xaml
    /// </summary>
    /// 

    public class BookElement
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Cover { get; set; }
    }

    public class Genre
    {
        public string Name { get; set; }
        public Genre(string nameLocal)
        {
            Name = nameLocal;
        }
    }

    public enum FilterStatus
    {
        DownToUp, //ZA, Увелечение
        UpToDown //AZ, Уменьшение
    }

    public partial class catalog : Page
    {
        private int catalog_selectedGenreID;
        private int readingList_selectedGenreID;
        public FilterStatus filterName;
        public FilterStatus filterRating;

        public int roleNumber;

        private Core core = new Core();

        public string Account_Name { get; set; }
        public string Account_Email { get; set; }
        public string Account_Login { get; set; }
        public string Account_Role { get; set; }
        public int Account_Id { get; set; }
        public int Account_FrozenStatus { get; set; }
        public string FrozenStatus { get; set; }
        public string Reason { get; set; }

        public List<BookElement> LoadBooks(string searchingValue)
        {
            List<BookElement> books = new List<BookElement>();

            string connectionString = core.GetConnectionLink();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = searchingValue;

                SqlCommand command = new SqlCommand(query, connection);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    books.Add(new BookElement()
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        Name = reader["name"].ToString(),
                        Cover = reader["cover"].ToString()
                    });
                }
            }

            return books;
        }

        public DataTable GetTableForFill(string queryLocal)
        {
            DataTable table = new DataTable();
            string connectionString = core.GetConnectionLink();
            using(SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand commandForFillReview = new SqlCommand(queryLocal, connection);
                SqlDataAdapter adapter = new SqlDataAdapter(commandForFillReview);
                adapter.Fill(table);
                return table;
            }
        }

        public catalog(int idAccount)
        {
            InitializeComponent();
            string connectionString = core.GetConnectionLink();
            Catalog_Genre.ItemsSource = GetGenres().DefaultView;
            ReadingList_Genre.ItemsSource = GetGenres().DefaultView;

            //Загрузка данных при аунтефикации
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT *, Role.name AS roleName FROM [User] JOIN Role ON [User].roleID = Role.id WHERE [User].id = @id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", idAccount);
                SqlDataReader reader = command.ExecuteReader();
                if(reader.Read())
                {
                    Account_Name = reader["name"].ToString();
                    Account_Login = reader["login"].ToString();
                    Account_Email = reader["email"].ToString();
                    Account_Role = reader["roleName"].ToString();
                    Account_FrozenStatus = Convert.ToInt32(reader["freezeStatus"]);
                    Account_Id = idAccount;

                    this.DataContext = null;
                    this.DataContext = this;
                }
            }

            Update_Global();
        }

        public DataTable GetGenres()
        {
            using (SqlConnection connection = new SqlConnection(core.GetConnectionLink()))
            {
                connection.Open();
                string query = @"SELECT id, name FROM Genre";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public void Update_DG_Catalog()
        {
            Catalog_BooksList.ItemsSource = LoadBooks("SELECT b.id, b.name, b.cover FROM Book b WHERE NOT EXISTS (SELECT 1 FROM FrozenBook f WHERE f.bookID = b.id)");
        }

        public void Update_DG_RequestRole()
        {
            DG_RequestRole.ItemsSource = GetTableForFill(@"SELECT 
            *, 
            'Новая заявка на роль ' + Role.name + ' от пользователя ' + [User].name AS RequestRole_NameSet, 
            CAST(RequestRole.[description] AS NVARCHAR(MAX)) AS RequestRole_Description,
            [User].id AS UserID
            FROM RequestRole 
            JOIN [User] ON RequestRole.userID = [User].id 
            JOIN Role ON RequestRole.targetRoleID = Role.id").DefaultView;
        }
        public void Update_DG_Users()
        {
            DG_Users.ItemsSource = null;
            DG_Users.ItemsSource = GetTableForFill(@"SELECT 
            *, 
            [User].name AS Users_Name, 
            [User].email AS Users_Email, 
            [User].login AS Users_Login, 
            [User].password AS Users_Password, 
            Role.name AS Users_Role 
            FROM [User] 
            JOIN Role ON Role.id = [User].roleID").DefaultView;
        }
        public void Update_DG_ComplaintBooks()
        {
            DG_Complaint_Books.ItemsSource = GetTableForFill(@"
            SELECT 
                *,
                'От ' + UserSource.name + ': Жалоба на ' + Target.name AS Complaint_Books_NameSet,
                'По причине: ' + Complaint.reason AS Complaint_Books_Reason,
                CAST(Complaint.[description] AS NVARCHAR(MAX)) AS Complaint_Books_Description,
                Complaint.targetBookID AS ComplaintTargetID
            FROM [ComplaintBook] AS Complaint
            JOIN [Book] AS Target ON Complaint.targetBookID = Target.id
            JOIN [User] AS UserSource ON Complaint.userID = UserSource.id").DefaultView;
        }
        public void Update_DG_ComplaintUsers()
        {
            DG_Complaint_Users.ItemsSource = GetTableForFill(@"
            SELECT 
                *,
                'От ' + UserSource.name + ': Жалоба на ' + Target.name AS Complaint_Users_NameSet,
                'По причине: ' + Complaint.reason AS Complaint_Users_Reason,
                CAST(Complaint.[description] AS NVARCHAR(MAX)) AS Complaint_Users_Description,
                Complaint.targetUserID AS ComplaintTargetID
            FROM [ComplaintUser] AS Complaint
            JOIN [User] AS Target ON Complaint.targetUserID = Target.id
            JOIN [User] AS UserSource ON Complaint.userID = UserSource.id").DefaultView;
        }
        public void Update_DG_ComplaintReviews()
        {
            DG_Complaint_Reviews.ItemsSource = GetTableForFill(@"
            SELECT 
                *,
                'От ' + UserSource.name + ': Жалоба на отзыв пользователя ' + UserSourceReview.name AS Complaint_Reviews_NameSet,
                'Комментарий отзыва: ' + ISNULL(CAST(Target.[description] AS NVARCHAR(MAX)), '') AS Complaint_Reviews_Comentary,
                'По причине: ' + Complaint.reason AS Complaint_Reviews_Reason,
                CAST(Complaint.[description] AS NVARCHAR(MAX)) AS Complaint_Reviews_Description,
                Complaint.targetReviewID AS ComplaintTargetID
            FROM [ComplaintReview] AS Complaint
            JOIN [Review] AS Target ON Complaint.targetReviewID = Target.id
            JOIN [User] AS UserSource ON Complaint.userID = UserSource.id
            JOIN [User] AS UserSourceReview ON Target.userID = UserSourceReview.id").DefaultView;
        }
        public void Update_DG_FrozenBooks()
        {
            DG_Frozen_Books.ItemsSource = GetTableForFill(@"
            SELECT 
                *,
                Target.name AS Frozen_Books_NameSet,
                'По причине: ' + Frozen.reason AS Frozen_Books_Reason,
                CAST(Frozen.[description] AS NVARCHAR(MAX)) AS Frozen_Books_Description
            FROM [FrozenBook] AS Frozen
            JOIN [Book] AS Target ON Frozen.bookID = Target.id").DefaultView;
        }
        public void Update_DG_FrozenUsers()
        {
            DG_Frozen_Users.ItemsSource = GetTableForFill(@"
            SELECT 
                *,
                Target.name AS Frozen_Users_NameSet,
                'По причине: ' + Frozen.reason AS Frozen_Users_Reason,
                CAST(Frozen.[description] AS NVARCHAR(MAX)) AS Frozen_Users_Description
            FROM [FrozenUser] AS Frozen
            JOIN [User] AS Target ON Frozen.userID = Target.id").DefaultView;
        }
        public void Update_DG_FrozenReviews()
        {
            DG_Frozen_Reviews.ItemsSource = GetTableForFill(@"
            SELECT 
                *,
                'Отзыв пользователя ' + UserSourceReview.name AS Frozen_Reviews_NameSet,
                'Комментарий отзыва: ' + ISNULL(CAST(Target.[description] AS NVARCHAR(MAX)), '') AS Frozen_Reviews_Comentary,
                'По причине: ' + Frozen.reason AS Frozen_Reviews_Reason,
                CAST(Frozen.[description] AS NVARCHAR(MAX)) AS Frozen_Reviews_Description
            FROM [FrozenReview] AS Frozen
            JOIN [Review] AS Target ON Frozen.reviewID = Target.id
            JOIN [User] AS UserSourceReview ON Target.userID = UserSourceReview.id").DefaultView;
        }
        public void Update_DG_UnfreezingBooks()
        {
            DG_Unfreeze_Books.ItemsSource = GetTableForFill(@"
            SELECT 
                *,
                'От ' + UserSource.name + ': Запрос на разморозку ' + Target.name AS Unfreeze_Books_NameSet,
                CAST(Request.[description] AS NVARCHAR(MAX)) AS Unfreeze_Books_Description,
                Request.targetBookID AS TargetID
            FROM [RequestUnfreezeBook] AS Request
            JOIN [Book] AS Target ON Request.targetBookID = Target.id
            JOIN [User] AS UserSource ON Request.userID = UserSource.id").DefaultView;
        }
        public void Update_DG_UnfreezingUsers()
        {
            DG_Unfreeze_Users.ItemsSource = GetTableForFill(@"
            SELECT 
                *,
                'От ' + UserSource.name + ': Запрос на разморозку ' + Target.name AS Unfreeze_Users_NameSet,
                CAST(Request.[description] AS NVARCHAR(MAX)) AS Unfreeze_Users_Description,
                Request.targetUserID AS TargetID
            FROM [RequestUnfreezeUser] AS Request
            JOIN [User] AS Target ON Request.targetUserID = Target.id
            JOIN [User] AS UserSource ON Request.userID = UserSource.id").DefaultView;
        }
        public void Update_DG_UnfreezingReviews()
        {
            DG_Unfreeze_Reviews.ItemsSource = GetTableForFill(@"
            SELECT 
                *,
                'От ' + UserSource.name + ': Запрос на разморозку отзыва пользователя ' + UserSourceReview.name AS Unfreeze_Reviews_NameSet,
                'Комментарий отзыва: ' + ISNULL(CAST(Target.[description] AS NVARCHAR(MAX)), '') AS Unfreeze_Reviews_Comentary,
                CAST(Request.[description] AS NVARCHAR(MAX)) AS Unfreeze_Reviews_Description,
                Request.targetReviewID AS TargetID
            FROM [RequestUnfreezeReview] AS Request
            JOIN [Review] AS Target ON Request.targetReviewID = Target.id
            JOIN [User] AS UserSource ON Request.userID = UserSource.id
            JOIN [User] AS UserSourceReview ON Target.userID = UserSourceReview.id").DefaultView;
        }

        private void EditBook(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            DataRowView row = button.DataContext as DataRowView;
            int bookID = Convert.ToInt32(row["id"]);
            NavigationService.Navigate(new Book_Edit(Account_Id, bookID));
        }

        public void SendRequestUnfreezeBook(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            DataRowView row = button.DataContext as DataRowView;
            int bookID = Convert.ToInt32(row["id"]);
            RequestUnfreezeBook requestUnfreezeBook = new RequestUnfreezeBook(bookID, Account_Id);
            requestUnfreezeBook.Show();
        }

        public void FrozenBooksAdmin_Decline(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            DataRowView row = button.DataContext as DataRowView;
            int bookID = Convert.ToInt32(row["id"]);
            RequestUnfreezeBook requestUnfreezeBook = new RequestUnfreezeBook(bookID, Account_Id);
            requestUnfreezeBook.Show();
        }














        //Установка роли автора
        private void RequestRole_Accept(object sender, RoutedEventArgs e) 
        {
            Button button = sender as Button;
            DataRowView row = button.DataContext as DataRowView;
            int idLocal = Convert.ToInt32(row["id"]);
            int idUser = Convert.ToInt32(row["UserID"]);
            using (SqlConnection connection = new SqlConnection(core.GetConnectionLink()))
            {
                connection.Open();
                string query = @"UPDATE [User] SET roleID = @roleID WHERE id = @id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", idUser);
                command.Parameters.AddWithValue("@roleID", Convert.ToInt32(2));
                command.ExecuteNonQuery();
            }
            DeleteFromDG("RequestRole", idLocal);
            Update_DG_RequestRole();
            Update_DG_Users();
        }
        //Удаление заявления из списка БД
        private void RequestRole_Refuse(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            DataRowView row = button.DataContext as DataRowView;
            int idLocal = Convert.ToInt32(row["id"]);
            DeleteFromDG("RequestRole", idLocal);
            Update_DG_RequestRole();
        }

        private void Users_Settings(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            DataRowView row = button.DataContext as DataRowView;
            int localID = Convert.ToInt32(row["id"]);
            UserSettingsOption window = new UserSettingsOption(localID, Account_Id);
            window.Show();
        }

        private void Complaint_Books_Accept(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            DataRowView row = button.DataContext as DataRowView;
            int idLocal = Convert.ToInt32(row.Row["id"]);
            InsertFrozenByComplaint("FrozenBook", "ComplaintBook", idLocal, "bookID", "targetBookID");
            DeleteFromDG("ComplaintBook", idLocal);
            Update_DG_ComplaintBooks();
            Update_DG_FrozenBooks();
            Update_DG_Catalog();
        }

        private void Complaint_Books_Refuse(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            DataRowView row = button.DataContext as DataRowView;
            int idLocal = Convert.ToInt32(row.Row["id"]);
            DeleteFromDG("ComplaintBook", idLocal);
            Update_DG_ComplaintBooks();
        }

        private void Complaint_Users_Accept(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            DataRowView row = button.DataContext as DataRowView;
            int idLocal = Convert.ToInt32(row.Row["id"]);
            InsertFrozenByComplaint("FrozenUser", "ComplaintUser", idLocal, "userID", "targetUserID");
            DeleteFromDG("ComplaintUser", idLocal);
            Update_DG_ComplaintUsers();
            Update_DG_FrozenUsers();
        }

        private void Complaint_Users_Refuse(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            DataRowView row = button.DataContext as DataRowView;
            int idLocal = Convert.ToInt32(row.Row["id"]);
            DeleteFromDG("ComplaintUser", idLocal);
            Update_DG_ComplaintUsers();
        }

        private void Complaint_Reviews_Accept(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            DataRowView row = button.DataContext as DataRowView;
            int idLocal = Convert.ToInt32(row.Row["id"]);
            InsertFrozenByComplaint("FrozenReview", "ComplaintReview", idLocal, "reviewID", "targetReviewID");
            DeleteFromDG("ComplaintReview", idLocal);
            Update_DG_ComplaintReviews();
            Update_DG_FrozenReviews();
        }

        private void Complaint_Reviews_Refuse(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            DataRowView row = button.DataContext as DataRowView;
            int idLocal = Convert.ToInt32(row.Row["id"]);
            DeleteFromDG("ComplaintReview", idLocal);
            Update_DG_ComplaintReviews();
        }

        private void Frozen_Books_Unfreeze(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            DataRowView row = button.DataContext as DataRowView;
            int idLocal = Convert.ToInt32(row.Row["id"]);
            Update_DG_FrozenAuthorBooks();
            DeleteFromDG("FrozenBook", idLocal);
            Update_DG_FrozenBooks();
            Update_DG_Catalog();
        }

        private void Frozen_Users_Unfreeze(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            DataRowView row = button.DataContext as DataRowView;
            int idLocal = Convert.ToInt32(row.Row["id"]);
            DeleteFromDG("FrozenUser", idLocal);
            Update_DG_FrozenUsers();
            Update_DG_Catalog();
        }

        private void Frozen_Reviews_Unfreeze(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            DataRowView row = button.DataContext as DataRowView;
            int idLocal = Convert.ToInt32(row.Row["id"]);
            DeleteFromDG("FrozenReview", idLocal);
            Update_DG_FrozenReviews();
            Update_DG_Catalog();
        }

        private void Unfreeze_Books_Accept(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            DataRowView row = button.DataContext as DataRowView;
            int idLocal = Convert.ToInt32(row.Row["id"]);
            DeleteFrozenByRequest("FrozenBook", "RequestUnfreezeBook", idLocal, "bookID", "targetBookID");
            Update_DG_FrozenAuthorBooks();
            DeleteFromDG("RequestUnfreezeBook", idLocal);
            Update_DG_UnfreezingBooks();
            Update_DG_Catalog();
        }

        private void Unfreeze_Books_Refuse(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            DataRowView row = button.DataContext as DataRowView;
            int idLocal = Convert.ToInt32(row.Row["id"]);
            DeleteFromDG("RequestUnfreezeBook", idLocal);
            Update_DG_UnfreezingBooks();
        }

        private void Unfreeze_Users_Accept(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            DataRowView row = button.DataContext as DataRowView;
            int idLocal = Convert.ToInt32(row.Row["id"]);
            DeleteFrozenByRequest("FrozenUser", "RequestUnfreezeUser", idLocal, "userID", "targetUserID");
            DeleteFromDG("RequestUnfreezeUser", idLocal);
            Update_DG_UnfreezingUsers();
        }

        private void Unfreeze_Users_Refuse(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            DataRowView row = button.DataContext as DataRowView;
            int idLocal = Convert.ToInt32(row.Row["id"]);
            DeleteFromDG("RequestUnfreezeUser", idLocal);
            Update_DG_UnfreezingUsers();
        }

        private void Unfreeze_Reviews_Accept(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            DataRowView row = button.DataContext as DataRowView;
            int idLocal = Convert.ToInt32(row.Row["id"]);
            DeleteFrozenByRequest("FrozenReview", "RequestUnfreezeReview", idLocal, "reviewID", "targetReviewID");
            DeleteFromDG("RequestUnfreezeReview", idLocal);
            Update_DG_UnfreezingReviews();
        }

        private void Unfreeze_Reviews_Refuse(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            DataRowView row = button.DataContext as DataRowView;
            int idLocal = Convert.ToInt32(row.Row["id"]);
            DeleteFromDG("RequestUnfreezeReview", idLocal);
            Update_DG_UnfreezingReviews();
        }






        public void DeleteFromDG(string nameTable, int id)
        {
            using (SqlConnection connection = new SqlConnection(core.GetConnectionLink()))
            {
                connection.Open();
                string query = $"DELETE FROM [{nameTable}] WHERE id = @id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }
        }

        public void InsertFrozenByComplaint(string frozenTable, string complaintTable, int idComplaint, string targetName, string complaintTargetName)
        {
            using (SqlConnection connection = new SqlConnection(core.GetConnectionLink()))
            {
                connection.Open();

                int targetID = -1;
                string reasonValue = "";
                string descriptionValue = "";

                string queryCheck = $"SELECT * FROM [{complaintTable}] WHERE id = @id";
                SqlCommand commandCheck = new SqlCommand(queryCheck, connection);
                commandCheck.Parameters.AddWithValue("@id", idComplaint);
                using (SqlDataReader reader = commandCheck.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        targetID = Convert.ToInt32(reader[$"{complaintTargetName}"]);
                        reasonValue = reader["reason"].ToString();
                        descriptionValue = reader["description"].ToString();
                    }
                }


                string queryInsert = $"INSERT INTO [{frozenTable}] ({targetName}, reason, description) VALUES (@targetID, @reason, @description)";
                SqlCommand commandInsert = new SqlCommand(queryInsert, connection);
                commandInsert.Parameters.AddWithValue("@targetID", targetID);
                commandInsert.Parameters.AddWithValue("@reason", reasonValue);
                commandInsert.Parameters.AddWithValue("@description", descriptionValue);
                commandInsert.ExecuteNonQuery();
            }
        }

        public void DeleteFrozenByRequest(string frozenTable, string requestTable, int idRequest, string targetName, string requestTargetName)
        {
            //Получаем targetID у Request
            //Находим по этому targetID заморозку из Frozen
            //Получаем от него его же айди
            //Удаляем его из списка

            using (SqlConnection connection = new SqlConnection(core.GetConnectionLink()))
            {
                connection.Open();

                int targetID = -1;

                string queryCheck = $"SELECT * FROM [{requestTable}] WHERE id = @id";
                SqlCommand commandCheck = new SqlCommand(queryCheck, connection);
                commandCheck.Parameters.AddWithValue("@id", idRequest);
                using (SqlDataReader reader = commandCheck.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        targetID = Convert.ToInt32(reader[$"{requestTargetName}"]);
                    }
                }

                string query = $"DELETE FROM [{frozenTable}] WHERE {targetName} = @id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", targetID);
                command.ExecuteNonQuery();
            }
        }

































        private void AddBook_Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Book_Edit(Account_Id));
        }

        private void ApplyingWriter_Button_Click(object sender, RoutedEventArgs e)
        {
            RequestAuthor window = new RequestAuthor(Account_Id, 2);
            window.Show();
        }

        private void DisputeAccount_Button_Click(object sender, RoutedEventArgs e)
        {
            RequestUnfreezeUser window = new RequestUnfreezeUser(Account_Id, Account_Id);
            window.Show();
        }

        private void BooksList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Catalog_BooksList.SelectedItem != null)
            {
                BookElement selectedBook = (BookElement)Catalog_BooksList.SelectedItem;
                NavigationService.Navigate(new Book_Info(selectedBook.Id, Account_Id));
            }
        }

        private void Catalog_Search_Button_Click(object sender, RoutedEventArgs e)
        {
            List<BookElement> books = new List<BookElement>();
            string connectionString = core.GetConnectionLink();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                if(catalog_selectedGenreID == 0)
                {
                    string query = $"SELECT b.id, b.name, a.name AS authorName, ISNULL(AVG(CAST(r.rating AS FLOAT)), 0) AS avgRating " +
                    $"FROM Book b " +
                    $"JOIN [User] a ON a.id = b.authorID " +
                    $"LEFT JOIN Review r ON r.bookID = b.id " +
                    $"WHERE NOT EXISTS (SELECT 1 FROM FrozenBook f WHERE f.bookID = b.id) " +
                    $"AND (b.name LIKE @search OR a.name LIKE @search) " +
                    $"GROUP BY b.id, b.name, a.name {sortQuery_catalog}";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@search", "%" + Catalog_SearchText.Text + "%");
                    SqlDataReader sqlDataReader = command.ExecuteReader();
                    SqlDataReader reader = sqlDataReader;

                    while (reader.Read())
                    {
                        books.Add(new BookElement()
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Name = reader["name"].ToString()
                        });
                    }
                }
                else
                {
                    string query = $"SELECT b.id, b.name, a.name AS authorName, ISNULL(AVG(CAST(r.rating AS FLOAT)), 0) AS avgRating " +
                    $"FROM Book b " +
                    $"JOIN [User] a ON a.id = b.authorID " +
                    $"LEFT JOIN Review r ON r.bookID = b.id " +
                    $"WHERE NOT EXISTS (SELECT 1 FROM FrozenBook f WHERE f.bookID = b.id) " +
                    $"AND (b.name LIKE @search OR a.name LIKE @search) " +
                    $"AND b.genreID = @genreID " +
                    $"GROUP BY b.id, b.name, a.name {sortQuery_catalog}";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@genreID", catalog_selectedGenreID);
                    command.Parameters.AddWithValue("@search", "%" + Catalog_SearchText.Text + "%");
                    SqlDataReader sqlDataReader = command.ExecuteReader();
                    SqlDataReader reader = sqlDataReader;

                    while (reader.Read())
                    {
                        books.Add(new BookElement()
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Name = reader["name"].ToString()
                        });
                    }
                }
            }

            Catalog_BooksList.ItemsSource = books;
        }

        string sortQuery_catalog;

        private void Catalog_FilterName_Button_Click(object sender, RoutedEventArgs e)
        {
            switch (filterName)
            {
                case FilterStatus.UpToDown:
                    filterName = FilterStatus.DownToUp;
                    sortQuery_catalog = "ORDER BY b.name DESC";
                    Catalog_FilterName_View.Source = new BitmapImage(new Uri("/Icons/Star/sortZA.png", UriKind.Relative));
                break;

                case FilterStatus.DownToUp:
                    filterName = FilterStatus.UpToDown;
                    sortQuery_catalog = "ORDER BY b.name ASC";
                    Catalog_FilterName_View.Source = new BitmapImage(new Uri("/Icons/Star/sortAZ.png", UriKind.Relative));
                break;
            }
        }

        private void Catalog_FilterRating_Button_Click(object sender, RoutedEventArgs e)
        {
            switch (filterRating)
            {
                case FilterStatus.UpToDown:
                    filterRating = FilterStatus.DownToUp;
                    sortQuery_catalog = "ORDER BY avgRating DESC";
                    Catalog_FilterRating_View.Source = new BitmapImage(new Uri("/Icons/Star/sortUp.png", UriKind.Relative));
                break;

                case FilterStatus.DownToUp:
                    filterRating = FilterStatus.UpToDown;
                    sortQuery_catalog = "ORDER BY avgRating ASC";
                    Catalog_FilterRating_View.Source = new BitmapImage(new Uri("/Icons/Star/sortDown.png", UriKind.Relative));
                break;
            }
        }

        private void Catalog_Genre_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            catalog_selectedGenreID = Convert.ToInt32(Catalog_Genre.SelectedValue);
        }





        private void ReadingList_Search_Button_Click(object sender, RoutedEventArgs e)
        {
            Update_DG_ReadingList();
        }

        public void Update_DG_ReadingList()
        {
            ReadingList_BooksList_Abandoned.ItemsSource = LoadBooksCategories(1);
            ReadingList_BooksList_Planned.ItemsSource = LoadBooksCategories(2);
            ReadingList_BooksList_Reading.ItemsSource = LoadBooksCategories(3);
            ReadingList_BooksList_WillRead.ItemsSource = LoadBooksCategories(4);
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Update_Global();
        }

        public void Update_DG_AuthorBooks()
        {
            using (SqlConnection connection = new SqlConnection(core.GetConnectionLink()))
            {
                connection.Open();
                string query = @"SELECT b.id, b.name, b.cover FROM Book b WHERE authorID = @id AND NOT EXISTS (SELECT 1 FROM FrozenBook f WHERE f.bookID = b.id)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", Account_Id);
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable authorBooks = new DataTable();
                adapter.Fill(authorBooks);
                DataGrid_AuthorBooks.ItemsSource = authorBooks.DefaultView;
            }
        }

        public void Update_DG_FrozenAuthorBooks()
        {
            using (SqlConnection connection = new SqlConnection(core.GetConnectionLink()))
            {
                connection.Open();
                string query = @"SELECT b.id, b.name, b.cover FROM Book b WHERE authorID = @id AND EXISTS (SELECT 1 FROM FrozenBook f WHERE f.bookID = b.id)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", Account_Id);
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable authorBooks = new DataTable();
                adapter.Fill(authorBooks);
                DataGrid_FrozenBooks.ItemsSource = authorBooks.DefaultView;
            }
        }

        public void Update_Global()
        {
            string connectionString = core.GetConnectionLink();


            //Распределение функций по ролям
            switch (Account_Role)
            {
                case "Пользователь":
                    Part_Admin.IsEnabled = false;
                    Part_Author.IsEnabled = false;
                    break;

                case "Автор":
                    Part_Admin.IsEnabled = false;
                    Part_Author.IsEnabled = true;
                    break;

                case "Администратор":
                    Part_Admin.IsEnabled = true;
                    Part_Author.IsEnabled = true;
                    break;
            }

            FrozenStatus = "Не заморожен";
            Reason = "Отсуствуют";
            DisputeAccount_Button.IsEnabled = false;

            //Проверка: Занесен ли пользователь в список замороженных
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM [FrozenUser] WHERE [FrozenUser].userID = @id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", Account_Id);
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    FrozenStatus = "Заморожен";
                    Reason = reader["reason"].ToString();
                    DisputeAccount_Button.IsEnabled = true;
                    Part_Admin.IsEnabled = false;
                    Part_Author.IsEnabled = false;
                    Part_Catalog.IsEnabled = false;
                    Part_ReadingList.IsEnabled = false;
                }
            }

            //Вывод всех отзывов от пользователя
            string queryLocal = @"SELECT [Book].name AS BookName, [Review].rating AS Rating, Review.description AS Description, Review.date AS Date FROM Review 
            JOIN [Book] on [Review].bookID = [Book].id
            WHERE [Review].userID = @id";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand commandForFillReview = new SqlCommand(queryLocal, connection);
                commandForFillReview.Parameters.AddWithValue("@id", Account_Id);
                SqlDataAdapter adapter = new SqlDataAdapter(commandForFillReview);
                DataTable table = new DataTable();
                adapter.Fill(table);
                DataGrid_AllReviewByUser.ItemsSource = table.DefaultView;
            }

            Update_DG_AuthorBooks();
            Update_DG_FrozenAuthorBooks();
            Update_DG_Catalog();
            Update_DG_ReadingList();
            Update_DG_RequestRole();
            Update_DG_Users();
            Update_DG_ComplaintBooks();
            Update_DG_ComplaintReviews();
            Update_DG_ComplaintUsers();
            Update_DG_FrozenBooks();
            Update_DG_FrozenUsers();
            Update_DG_FrozenReviews();
            Update_DG_UnfreezingBooks();
            Update_DG_UnfreezingUsers();
            Update_DG_UnfreezingReviews();
        }

        public List<BookElement> LoadBooksCategories(int categoryID)
        {
            List<BookElement> books = new List<BookElement>();

            using (SqlConnection connection = new SqlConnection(core.GetConnectionLink()))
            {
                connection.Open();

                string query = $@"SELECT 
                    b.id,
                    b.name,
                    b.cover,
                    a.name AS authorName,
                    ISNULL(AVG(CAST(r.rating AS FLOAT)), 0) AS avgRating

                FROM Book b

                JOIN [User] a ON a.id = b.authorID
                JOIN ReadingList rl ON rl.bookID = b.id
                LEFT JOIN Review r ON r.bookID = b.id

                WHERE 
                    rl.userID = @userID
                    AND rl.categoryID = @categoryID

                    AND NOT EXISTS (
                        SELECT 1 FROM FrozenBook f WHERE f.bookID = b.id
                    )

                    AND (
                        @search IS NULL 
                        OR b.name LIKE @search 
                        OR a.name LIKE @search
                    )

                    AND (@genreID = 0 OR b.genreID = @genreID)

                GROUP BY 
                    b.id,
                    b.name,
                    b.cover,
                    a.name

                {sortQuery_readingList}";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@userID", Account_Id);
                command.Parameters.AddWithValue("@categoryID", categoryID);

                if (string.IsNullOrWhiteSpace(ReadingList_SearchText.Text))
                    command.Parameters.AddWithValue("@search", DBNull.Value);
                else
                    command.Parameters.AddWithValue("@search", "%" + ReadingList_SearchText.Text + "%");

                command.Parameters.AddWithValue("@genreID", readingList_selectedGenreID);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        books.Add(new BookElement()
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Name = reader["name"].ToString()
                        });
                    }
                }
            }

            return books;
        }

        string sortQuery_readingList;

        private void ReadingList_FilterName_Button_Click(object sender, RoutedEventArgs e)
        {
            switch (filterName)
            {
                case FilterStatus.UpToDown:
                    filterName = FilterStatus.DownToUp;
                    sortQuery_readingList = "ORDER BY b.name DESC";
                    ReadingList_FilterRating_View.Source = new BitmapImage(new Uri("/Icons/Star/sortZA.png", UriKind.Relative));
                    break;

                case FilterStatus.DownToUp:
                    filterName = FilterStatus.UpToDown;
                    sortQuery_readingList = "ORDER BY b.name ASC";
                    ReadingList_FilterRating_View.Source = new BitmapImage(new Uri("/Icons/Star/sortAZ.png", UriKind.Relative));
                    break;
            }
        }

        private void ReadingList_FilterRating_Button_Click(object sender, RoutedEventArgs e)
        {
            switch (filterRating)
            {
                case FilterStatus.UpToDown:
                    filterRating = FilterStatus.DownToUp;
                    sortQuery_readingList = "ORDER BY avgRating DESC";
                    ReadingList_FilterRating_View.Source = new BitmapImage(new Uri("/Icons/Star/sortUp.png", UriKind.Relative));
                    break;

                case FilterStatus.DownToUp:
                    filterRating = FilterStatus.UpToDown;
                    sortQuery_readingList = "ORDER BY avgRating ASC";
                    ReadingList_FilterRating_View.Source = new BitmapImage(new Uri("/Icons/Star/sortDown.png", UriKind.Relative));
                    break;
            }
        }

        private void ReadingList_Genre_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            readingList_selectedGenreID = Convert.ToInt32(ReadingList_Genre.SelectedValue);
        }
    }
}
