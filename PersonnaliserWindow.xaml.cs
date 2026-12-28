using System.Windows;
using System.Windows.Controls;

namespace KHALID
{
    public partial class PersonnaliserWindow : Window
    {
        private DataGrid _dataGrid;

        public PersonnaliserWindow(DataGrid dataGrid)
        {
            InitializeComponent();
            _dataGrid = dataGrid;
            ChargerColonnes();
        }

        private void ChargerColonnes()
        {
            foreach (DataGridColumn col in _dataGrid.Columns)
            {
                CheckBox chk = new CheckBox();
                chk.Content = col.Header.ToString();
                chk.IsChecked = col.Visibility == Visibility.Visible;
                chk.Tag = col; // نخزن العمود
                chk.Margin = new Thickness(5);
                panelColonnes.Children.Add(chk);
            }
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {
            foreach (CheckBox chk in panelColonnes.Children)
            {
                DataGridColumn col = chk.Tag as DataGridColumn;
                col.Visibility = chk.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
            }
            this.DialogResult = true;
            this.Close();
        }

        private void btnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
