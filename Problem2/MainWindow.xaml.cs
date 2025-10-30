using Newtonsoft.Json;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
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

namespace Problem2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private static readonly HttpClient http = new HttpClient();
        private void ClearFields()
        {
            txtName.Text = "";
            txtStatus.Text = "";
            txtOfficialSite.Text = "";
            txtSummary.Text = "";
            imgPoster.Source = null;
        }
        private static string StripHtml(string html)
        {
            return Regex.Replace(html, "<.*?>", string.Empty);
        }
        public MainWindow()
        {
            
            InitializeComponent();

            txtShow.Focus();

            // https://api.tvmaze.com/singlesearch/shows?q=REPLACE_WITH_USER_INPUT_HERE


        }

        private async void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            string showName = txtShow.Text.Trim();
            if (string.IsNullOrWhiteSpace(showName))
            {
                MessageBox.Show("Please enter a show name.");
                return;
            }

            string url = $"https://api.tvmaze.com/singlesearch/shows?q={Uri.EscapeDataString(showName)}";

            try
            {
                var resp = await http.GetAsync(url);

                if (resp.StatusCode == HttpStatusCode.NotFound)
                {
                    ClearFields();
                    MessageBox.Show("No data found for that show.");
                    return;
                }

                resp.EnsureSuccessStatusCode();

                string json = await resp.Content.ReadAsStringAsync();
                var show = JsonConvert.DeserializeObject<TvShow>(json);

                if (show == null)
                {
                    ClearFields();
                    MessageBox.Show("No data returned.");
                    return;
                }

                txtName.Text = show.Name ?? "";
                txtStatus.Text = show.Status ?? "";
                txtOfficialSite.Text = show.OfficialSite ?? "";
                txtSummary.Text = WebUtility.HtmlDecode(StripHtml(show.Summary ?? ""));

                if (!string.IsNullOrWhiteSpace(show.Image?.Medium))
                {
                    try
                    {
                        var bmp = new BitmapImage();
                        bmp.BeginInit();
                        bmp.UriSource = new Uri(show.Image.Medium, UriKind.Absolute);
                        bmp.CacheOption = BitmapCacheOption.OnLoad;
                        bmp.EndInit();
                        imgPoster.Source = bmp;
                    }
                    catch
                    {
                        imgPoster.Source = null;
                    }
                }
                else
                {
                    imgPoster.Source = null;
                }
            }
            catch
            {
                MessageBox.Show("Network or parsing error.");
            }
        }
    }
}