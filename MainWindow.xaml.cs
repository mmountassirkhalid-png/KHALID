using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace KHALID
{
    public class LigneBL
    {
        public string Reference { get; set; }
        public string Designation { get; set; }
        public int Qte { get; set; }
        public decimal PrixHT { get; set; }
        public decimal PrixTTC { get; set; }
        public decimal Remise { get; set; }
        public decimal MontantTTC { get { return Qte * PrixTTC * (1 - Remise/100); } }
    }

    public partial class MainWindow : Window
    {
        List<LigneBL> lignesBL = new List<LigneBL>();

        public MainWindow()
        {
            InitializeComponent();
            dgLignesBL.ItemsSource = lignesBL;
        }

        private void btnAjouter_Click(object sender, RoutedEventArgs e)
        {
            LigneBL ligne = new LigneBL
            {
                Reference = "ART00" + (lignesBL.Count + 1),
                Designation = "Article Test",
                Qte = 2,
                PrixHT = 100,
                PrixTTC = 120,
                Remise = 10
            };
            lignesBL.Add(ligne);
            dgLignesBL.Items.Refresh();
        }

        private void btnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            if(dgLignesBL.SelectedItem is LigneBL ligne)
            {
                lignesBL.Remove(ligne);
                dgLignesBL.Items.Refresh();
            }
        }

        private void btnPersonnaliser_Click(object sender, RoutedEventArgs e)
        {
            PersonnaliserWindow win = new PersonnaliserWindow(dgLignesBL);
            win.ShowDialog();
        }
    }
}
