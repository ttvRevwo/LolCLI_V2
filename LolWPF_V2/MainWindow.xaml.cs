using LolCLI_V2;
using LolCLI_V2.Models;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;

namespace LolWPF_V2
{
    public partial class MainWindow : Window
    {
        private string utolsoKereses = "";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Program.Beolvas();
            dgAdatok.ItemsSource = Program.hosok;
        }

        private void btnKereses_Click(object sender, RoutedEventArgs e)
        {
            string keresettSzoveg = tbxkeres.Text.Trim();
            utolsoKereses = keresettSzoveg;

            if (string.IsNullOrEmpty(keresettSzoveg))
            {
                dgAdatok.ItemsSource = Program.hosok;
            }
            else
            {
                var szurtLista = Program.hosok
                    .Where(h => h.Name.Contains(keresettSzoveg, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                dgAdatok.ItemsSource = szurtLista;
            }

            tbxkeres.Text = "";
        }

        private void btnMentes_Click(object sender, RoutedEventArgs e)
        {
            string fajlNev = string.IsNullOrEmpty(utolsoKereses) ? "teljes.txt" : $"{utolsoKereses}.txt";

            try
            {
                var aktualisHosok = dgAdatok.ItemsSource as System.Collections.IEnumerable;

                if (aktualisHosok == null) return;

                using (StreamWriter sw = new StreamWriter(fajlNev, false, Encoding.UTF8))
                {
                    foreach (Hos hos in aktualisHosok)
                    {
                        sw.WriteLine($"{hos.Name};{hos.HP}");
                    }
                }

                MessageBox.Show("Sikeres mentés", "Információ", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba történt", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}