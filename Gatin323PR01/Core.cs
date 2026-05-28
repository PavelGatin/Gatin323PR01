using Gatin323PR01.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Gatin323PR01
{
    internal class Core
    {
        public string GetConnectionLink()
        {
            //return @"Server=DESKTOP-24SO3HH;Database=323GatinUP01;Trusted_Connection=True;";
            return @"Server=bd-kip.fa.ru;Database=323GatinUP01;User Id=sa;Password=1qaz!QAZ";
        }

        public catalog GetCatalog()
        {
            MainWindow main = (MainWindow)Application.Current.MainWindow;
            catalog currentPage = main.MainFrame.Content as catalog;
            return currentPage;
        }

        public Book_Info GetBookInfo()
        {
            MainWindow main = (MainWindow)Application.Current.MainWindow;
            Book_Info currentPage = main.MainFrame.Content as Book_Info;
            return currentPage;
        }
    }
}
