using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Win32;
using Newtonsoft.Json;
using System.Xml;

namespace TechMap
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
 
    public partial class MainWindow : Window
    {
        private List<Part> parts = new List<Part>();
        private List<Operation> operations = new List<Operation>();

        public MainWindow()
        {
            InitializeComponent();
            UpdateParentAssemblyComboBox();
        }

        private void BtnAddPart_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var part = new Part
                {
                    PartNumber = txtPartNumber.Text,
                    PartName = txtPartName.Text,
                    Quantity = int.Parse(txtQuantity.Text),
                    Material = (cmbMaterial.SelectedItem as ComboBoxItem)?.Content.ToString(),
                    RollType = (cmbRollType.SelectedItem as ComboBoxItem)?.Content.ToString(),
                    Length = double.Parse(txtLength.Text),
                    Width = double.Parse(txtWidth.Text),
                    Thickness = double.Parse(txtThickness.Text),
                    Diameter = double.Parse(txtDiameter.Text),
                    ParentAssembly = (cmbParentAssembly.SelectedItem as ComboBoxItem)?.Content.ToString(),
                    IsAssembly = chkIsAssembly.IsChecked ?? false
                };

                parts.Add(part);
                RefreshPartsGrid();
                UpdateParentAssemblyComboBox();
                ClearInputFields();
                txtStatus.Text = "Деталь добавлена";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении детали: {ex.Message}");
            }
        }

        private void RefreshPartsGrid()
        {
            dgParts.ItemsSource = null;
            dgParts.ItemsSource = parts;
        }

        private void UpdateParentAssemblyComboBox()
        {
            cmbParentAssembly.Items.Clear();
            cmbParentAssembly.Items.Add(new ComboBoxItem { Content = "" });

            foreach (var assembly in parts.Where(p => p.IsAssembly).Select(p => p.PartNumber).Distinct())
            {
                cmbParentAssembly.Items.Add(new ComboBoxItem { Content = assembly });
            }
        }

        private void ClearInputFields()
        {
            txtPartNumber.Clear();
            txtPartName.Clear();
            txtQuantity.Text = "1";
            cmbMaterial.SelectedIndex = -1;
            cmbRollType.SelectedIndex = -1;
            txtLength.Text = "0";
            txtWidth.Text = "0";
            txtThickness.Text = "0";
            txtDiameter.Text = "0";
            cmbParentAssembly.SelectedIndex = 0;
            chkIsAssembly.IsChecked = false;
        }

        private void BtnOpenNorming_Click(object sender, RoutedEventArgs e)
        {
            var normingWindow = new NormingWindow(operations);
            if (normingWindow.ShowDialog() == true)
            {
                operations = normingWindow.Operations;
                txtStatus.Text = "Данные нормирования обновлены";
            }
        }

        private void BtnGenerateReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var excelService = new ExcelReportService();
                excelService.GenerateReport(parts, operations);
                txtStatus.Text = "Отчет создан успешно";
                MessageBox.Show("Отчет Excel создан успешно!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании отчета: {ex.Message}");
            }
        }

        private void BtnSaveData_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var saveDialog = new SaveFileDialog
                {
                    Filter = "TechMap Files (*.techmap)|*.techmap",
                    DefaultExt = ".techmap"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    var data = new TechMapData
                    {
                        Parts = parts,
                        Operations = operations
                    };

                    string json = JsonConvert.SerializeObject(data, Newtonsoft.Json.Formatting.Indented);
                    File.WriteAllText(saveDialog.FileName, json);
                    txtStatus.Text = "Данные сохранены";
                    MessageBox.Show("Данные успешно сохранены!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}");
            }
        }

        private void BtnLoadData_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var openDialog = new OpenFileDialog
                {
                    Filter = "TechMap Files (*.techmap)|*.techmap"
                };

                if (openDialog.ShowDialog() == true)
                {
                    string json = File.ReadAllText(openDialog.FileName);
                    var data = JsonConvert.DeserializeObject<TechMapData>(json);

                    parts = data.Parts;
                    operations = data.Operations;

                    RefreshPartsGrid();
                    UpdateParentAssemblyComboBox();
                    txtStatus.Text = "Данные загружены";
                    MessageBox.Show("Данные успешно загружены!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке: {ex.Message}");
            }
        }
    }

    public class Part
    {
        public string PartNumber { get; set; }
        public string PartName { get; set; }
        public int Quantity { get; set; }
        public string Material { get; set; }
        public string RollType { get; set; }
        public double Length { get; set; }
        public double Width { get; set; }
        public double Thickness { get; set; }
        public double Diameter { get; set; }
        public string ParentAssembly { get; set; }
        public bool IsAssembly { get; set; }

        public string Dimensions => RollType switch
        {
            "Лист" => $"{Length}x{Width}x{Thickness}",
            "Пруток" => $"Ø{Diameter}x{Length}",
            "Труба" => $"Ø{Diameter}x{Thickness}x{Length}",
            _ => $"{Length}x{Width}x{Thickness}"
        };
    }

    public class Operation
    {
        public string Name { get; set; }
        public int Rank { get; set; }
        public string Workshop { get; set; }
        public double Time { get; set; } // в часах
        public string PartNumber { get; set; }
    }

    public class TechMapData
    {
        public List<Part> Parts { get; set; } = new List<Part>();
        public List<Operation> Operations { get; set; } = new List<Operation>();
    }


}