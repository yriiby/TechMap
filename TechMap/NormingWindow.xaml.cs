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
using System.Windows.Shapes;



namespace TechMap
{
    /// <summary>
    /// Логика взаимодействия для NormingWindow.xaml
    /// </summary>
    public partial class NormingWindow : Window
    {
        public List<Operation> Operations { get; set; }

        public NormingWindow(List<Operation> existingOperations)
        {
            InitializeComponent();
            Operations = existingOperations ?? new List<Operation>();            
            RefreshOperationsGrid();
            LoadPartNumbers();
        }

        private void LoadPartNumbers()
        {
            var mainWindow = Application.Current.MainWindow as MainWindow;
            if (mainWindow != null)
            {
                if ((mainWindow.DataContext as dynamic)?.Parts is List<Part> parts)
                {
                    foreach (var part in parts.Select(p => p.PartNumber).Distinct())
                    {
                        cmbPartNumber.Items.Add(part);
                    }
                }
            }
        }

        private void BtnAddOperation_Click(object sender, RoutedEventArgs e)
        {
            if (cmbPartNumber.SelectedItem == null || string.IsNullOrEmpty(txtOperationName.Text))
            {
                MessageBox.Show("Заполните все обязательные поля");
                return;
            }

            var operation = new Operation
            {
                PartNumber = cmbPartNumber.SelectedItem.ToString(),
                Name = txtOperationName.Text,
                Rank = int.Parse((cmbRank.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "3"),
                Workshop = (cmbWorkshop.SelectedItem as ComboBoxItem)?.Content.ToString(),
                Time = double.Parse(txtTime.Text)
            };

            Operations.Add(operation);
            RefreshOperationsGrid();
            ClearInputFields();
        }

        private void RefreshOperationsGrid()
        {
            dgOperations.ItemsSource = null;
            dgOperations.ItemsSource = Operations;
        }

        private void ClearInputFields()
        {
            txtOperationName.Clear();
            cmbRank.SelectedIndex = 2; // разряд 3 по умолчанию
            cmbWorkshop.SelectedIndex = 0;
            txtTime.Text = "0";
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void CmbPartNumber_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var mainWindow = Application.Current.MainWindow as MainWindow;
            if (mainWindow != null)
            {
                if ((mainWindow.DataContext as dynamic)?.Parts is List<Part> parts)
                {
                    foreach (var part in parts.Select(p => p.PartNumber).Distinct())
                    {
                        cmbPartNumber.Items.Add(part);
                    }
                }
            }
        }
    }
}
