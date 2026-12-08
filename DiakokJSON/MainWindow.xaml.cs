
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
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

namespace DiakokJSON
{
    public partial class MainWindow : Window
    {
        public class Diak
        {
            public Nev név { get; set; }
            public string telefonszám { get; set; }
            public string emailcím { get; set; }
            public int zsebpénz { get; set; }
            public string telefontípus { get; set; }

            public Diak(Nev név, string telefonszám, string emailcím, int zsebpénz, string telefontípus)
            {
                this.név = név;
                this.telefonszám = telefonszám;
                this.emailcím = emailcím;
                this.zsebpénz = zsebpénz;
                this.telefontípus = telefontípus;
            }
        }

        public class Nev
        {
            public Nev(string keresztnév, string vezetéknév)
            {
                this.keresztnév = keresztnév;
                this.vezetéknév = vezetéknév;
            }

            public string keresztnév { get; set; }
            public string vezetéknév { get; set; }

            public override string ToString()
            {
                return vezetéknév + " " + keresztnév;
            }
        }

        public MainWindow()
        {
            InitializeComponent();
        }

        List<Diak> diakok;

        private void feldolgozas(object sender, RoutedEventArgs e)
        {
            string jsonfile = File.ReadAllText("diakok.json");

            MessageBox.Show(jsonfile);

            diakok = JsonSerializer.Deserialize<List<Diak>>(jsonfile);

            dataGrid.ItemsSource = diakok;
        }

        private void hozzaadas(object sender, RoutedEventArgs e)
        {
            try
            {
                if (diakok == null)
                {
                    diakok = new List<Diak>();
                }

                Nev nev = new Nev(keresztnev.Text, vezeteknev.Text);

                Diak ujdiak = new Diak(
                    nev,
                    telefonszam.Text,
                    email.Text,
                    int.Parse(zsebpenz.Text),
                    telefontípus.Text
                );

                diakok.Add(ujdiak);

                dataGrid.Items.Refresh();

                jsonkiiras();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void jsonkiiras()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            string fajlba = JsonSerializer.Serialize<List<Diak>>(diakok, options);

            File.WriteAllText("diakok.json", fajlba);
        }

        private void torles(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Diak)
            {
                diakok.Remove((Diak)dataGrid.SelectedItem);

                dataGrid.Items.Refresh();

                jsonkiiras();
            }
        }

        private void modosit(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dataGrid.SelectedItem is Diak)
                {
                    Diak d = (Diak)dataGrid.SelectedItem;

                    d.név.keresztnév = keresztnev.Text;
                    d.név.vezetéknév = vezeteknev.Text;
                    d.telefonszám = telefonszam.Text;
                    d.emailcím = email.Text;
                    d.zsebpénz = int.Parse(zsebpenz.Text);
                    d.telefontípus = telefontípus.Text;

                    dataGrid.Items.Refresh();

                    jsonkiiras();

                    MessageBox.Show("Sikeres módosítás!");
                }
                else
                {
                    MessageBox.Show("Válassz ki egy diákot!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void betoletes(object sender, SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedItem is Diak)
            {
                Diak d = (Diak)dataGrid.SelectedItem;

                vezeteknev.Text = d.név.vezetéknév;
                keresztnev.Text = d.név.keresztnév;
                telefonszam.Text = d.telefonszám;
                email.Text = d.emailcím;
                zsebpenz.Text = "" + d.zsebpénz;
                telefontípus.Text = d.telefontípus;
            }
        }
    }
}
