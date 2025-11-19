using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OfficeOpenXml;

namespace TechMap
{
    public class ExcelReportService
    {
        [Obsolete]
        public void GenerateReport(List<Part> parts, List<Operation> operations)
        {
            /*ExcelPackage.LicenseContext = LicenseContext.NonCommercial;*/
            ExcelPackage.License.SetNonCommercialOrganization("My Noncommercial organization"); //This will also set the Company property to the organization name provided in the argument.
            /*using (var package = new ExcelPackage(new FileInfo("MyWorkbook.xlsx")))
            {

            }*/

            /*using var package = new ExcelPackage();*/
            using var package = new ExcelPackage(new FileInfo("MyWorkbook.xlsx"));
                // Лист с деталями
                var partsWorksheet = package.Workbook.Worksheets.Add("Детали");
            partsWorksheet.Cells[1, 1].Value = "Номер детали";
            partsWorksheet.Cells[1, 2].Value = "Название";
            partsWorksheet.Cells[1, 3].Value = "Количество";
            partsWorksheet.Cells[1, 4].Value = "Материал";
            partsWorksheet.Cells[1, 5].Value = "Тип проката";
            partsWorksheet.Cells[1, 6].Value = "Размеры";
            partsWorksheet.Cells[1, 7].Value = "Родительская сборка";
            partsWorksheet.Cells[1, 8].Value = "Сборочная единица";

            int row = 2;
            foreach (var part in parts)
            {
                partsWorksheet.Cells[row, 1].Value = part.PartNumber;
                partsWorksheet.Cells[row, 2].Value = part.PartName;
                partsWorksheet.Cells[row, 3].Value = part.Quantity;
                partsWorksheet.Cells[row, 4].Value = part.Material;
                partsWorksheet.Cells[row, 5].Value = part.RollType;
                partsWorksheet.Cells[row, 6].Value = part.Dimensions;
                partsWorksheet.Cells[row, 7].Value = part.ParentAssembly;
                partsWorksheet.Cells[row, 8].Value = part.IsAssembly ? "Да" : "Нет";
                row++;
            }

            // Лист с операциями
            if (operations.Any())
            {
                var operationsWorksheet = package.Workbook.Worksheets.Add("Операции");
                operationsWorksheet.Cells[1, 1].Value = "Номер детали";
                operationsWorksheet.Cells[1, 2].Value = "Операция";
                operationsWorksheet.Cells[1, 3].Value = "Разряд";
                operationsWorksheet.Cells[1, 4].Value = "Цех";
                operationsWorksheet.Cells[1, 5].Value = "Время (ч)";

                row = 2;
                foreach (var operation in operations)
                {
                    operationsWorksheet.Cells[row, 1].Value = operation.PartNumber;
                    operationsWorksheet.Cells[row, 2].Value = operation.Name;
                    operationsWorksheet.Cells[row, 3].Value = operation.Rank;
                    operationsWorksheet.Cells[row, 4].Value = operation.Workshop;
                    operationsWorksheet.Cells[row, 5].Value = operation.Time;
                    row++;
                }
            }

            // Лист с итогами
            var summaryWorksheet = package.Workbook.Worksheets.Add("Итоги");
            summaryWorksheet.Cells[1, 1].Value = "Параметр";
            summaryWorksheet.Cells[1, 2].Value = "Значение";

            summaryWorksheet.Cells[2, 1].Value = "Общее количество деталей";
            summaryWorksheet.Cells[2, 2].Value = parts.Sum(p => p.Quantity);

            summaryWorksheet.Cells[3, 1].Value = "Количество уникальных деталей";
            summaryWorksheet.Cells[3, 2].Value = parts.Count;

            summaryWorksheet.Cells[4, 1].Value = "Количество сборочных единиц";
            summaryWorksheet.Cells[4, 2].Value = parts.Count(p => p.IsAssembly);

            if (operations.Any())
            {
                summaryWorksheet.Cells[5, 1].Value = "Общее время производства (ч)";
                summaryWorksheet.Cells[5, 2].Value = operations.Sum(o => o.Time);
            }

            // Сохранение файла
            var saveDialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx",
                FileName = $"TechMap_Report_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
            };

            if (saveDialog.ShowDialog() == true)
            {
                package.SaveAs(new FileInfo(saveDialog.FileName));
            }
        }
    }
}