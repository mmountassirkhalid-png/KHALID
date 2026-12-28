using System;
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
        }

        private void btnPersonnaliser_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Fenêtre de personnalisation");
        }
        
        private void btnAjouter_Click(object sender, RoutedEventArgs e){}
        private void btnSupprimer_Click(object sender, RoutedEventArgs e){}
    }
}
