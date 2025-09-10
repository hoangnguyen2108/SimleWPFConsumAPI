using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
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
using WpfApp1.Data;

namespace WpfApp1.View
{
    /// <summary>
    /// Interaction logic for NewVIews.xaml
    /// </summary>
    public partial class NewVIews : Window
    {
        public NewVIews()
        {
            InitializeComponent();
                   
        }

        private async void ArticlesDataGrid_Loaded(object sender, RoutedEventArgs e)
        {
            var root = new Root();
            using (var client = new HttpClient())
            {
                HttpResponseMessage message = await client.GetAsync("https://newsapi.org/v2/top-headlines?country=us&category=business&apiKey=c024966f6cc7481fb1d03385440be01a");
                if(message.IsSuccessStatusCode)
                {
                    var jstring = await message.Content.ReadAsStringAsync();
                    root = JsonConvert.DeserializeObject<Root>(jstring);
                    ArticlesDataGrid.ItemsSource = root.articles;
                }else
                {
                    MessageBox.Show("Error"); 
                }
            }
        }
    }
}
