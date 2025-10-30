using System.IO;
using System.Numerics;
using System.Text;
using System.Text.Json;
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

namespace Problem1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<FootBall_Players> FBPlayers = new List<FootBall_Players>();
        public MainWindow()
        {
            InitializeComponent();
            string filePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "football_players.csv");
            var lines = File.ReadAllLines(filePath).Skip(1); // skip header
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                FBPlayers.Add(new FootBall_Players
                {
                    Id = int.Parse(parts[0]),
                    FirstName = parts[1],
                    LastName = parts[2],
                    Age = int.Parse(parts[3]),
                    Position = parts[4],
                    Team = parts[5],
                    JerseyNumber = int.Parse(parts[6]),
                    Height = double.Parse(parts[7]),
                    Weight = double.Parse(parts[8]),
                    Hometown = parts[9]
                });
            }
            cboTeams.ItemsSource = FBPlayers.Select(p => p.Team).Distinct().OrderBy(t => t).ToList();
        }

        private void cboTeams_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cboTeams.SelectedItem == null)
            {
                lstPlayers.ItemsSource = null;
                return;
            }

            string team = cboTeams.SelectedItem.ToString();
            var playersInTeam = FBPlayers.Where(p => p.Team == team).ToList();
            lstPlayers.ItemsSource = playersInTeam;
        }

        private void lstPlayers_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var player = lstPlayers.SelectedItem as FootBall_Players;
            if (player != null)
            {
                txtID.Text = player.Id.ToString();
                txtFirstname.Text = player.FirstName.ToString();
                txtLastname.Text = player.LastName.ToString();
                txtAge.Text = player.Age.ToString();
                txtPosition.Text = player.Position.ToString();
                txtTeam.Text = player.Team.ToString();
                txtJerseyNumber.Text = player.JerseyNumber.ToString();
                txtHeight.Text = player.Height.ToString();
                txtWeight.Text = player.Weight.ToString();
                txtHometown.Text = player.Hometown.ToString();

            }
        }

        private void btnExport_Click(object sender, RoutedEventArgs e)
        {
            string selectedTeam = cboTeams.SelectedItem.ToString();

            var playersToExport = lstPlayers.Items.Cast<FootBall_Players>().ToList();

            string json = JsonSerializer.Serialize(playersToExport, new JsonSerializerOptions { WriteIndented = true });

            string fileName = $"{selectedTeam}_Players.json";

            string filePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);

            File.WriteAllText(filePath, json);

            MessageBox.Show($"Players exported successfully to {fileName}");
        }
    }
}