using MaysoednikovK.Model;
using MaysoednikovK.Windows.Windows;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MaysoednikovK.Windows.Pages
{
    /// <summary>
    /// Логика взаимодействия для FuelPage.xaml
    /// </summary>
    public partial class FuelPage : Page
    {
        private int? _currentUserId;

        public class FuelRecordItem
        {
            public string Date { get; set; }
            public string Technique { get; set; }
            public string FuelType { get; set; }
            public string Amount { get; set; }
            public string Cost { get; set; }
            public string Operator { get; set; }
        }

        public FuelPage(int? userId = null)
        {
            InitializeComponent();
            _currentUserId = userId;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (var context = new TechAccountingDBEntities())
                {
                    var fuelRecords = context.MFuelRecords
                        .OrderByDescending(f => f.FuelDate)
                        .ToList();

                    var items = fuelRecords.Select(f => new FuelRecordItem
                    {
                        Date = f.FuelDate.ToString("dd.MM.yyyy"),
                        Technique = GetTechniqueName(context, f.EquipmentID),
                        FuelType = GetFuelTypeName(context, f.FuelTypeID),
                        Amount = f.Amount.ToString("F0") + " л",
                        Cost = f.Cost.ToString("N0") + " ₽",
                        Operator = GetOperatorName(context, f.OperatorID)
                    }).ToList();

                    dgFuel.ItemsSource = items;

                    // Подсчет итогов за текущий месяц
                    DateTime currentMonth = DateTime.Now;
                    var monthRecords = context.MFuelRecords
                        .Where(f => f.FuelDate.Year == currentMonth.Year && f.FuelDate.Month == currentMonth.Month)
                        .ToList();

                    decimal totalAmount = monthRecords.Sum(f => f.Amount);
                    decimal totalCost = monthRecords.Sum(f => f.Cost);

                    txtTotalAmount.Text = totalAmount.ToString("F0") + " л";
                    txtTotalCost.Text = totalCost.ToString("N0") + " ₽";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка");
            }
        }

        private string GetTechniqueName(TechAccountingDBEntities context, int? equipmentId)
        {
            if (equipmentId == null) return "Неизвестно";
            var equipment = context.MEquipment.FirstOrDefault(e => e.EquipmentID == equipmentId);
            if (equipment == null) return "Неизвестно";
            var model = context.MEquipmentModels.FirstOrDefault(m => m.ModelID == equipment.ModelID);
            string modelName = model != null ? model.ModelName : "Неизвестно";
            return $"{modelName} ({equipment.StateNumber})";
        }

        private string GetFuelTypeName(TechAccountingDBEntities context, int? fuelTypeId)
        {
            if (fuelTypeId == null) return "Неизвестно";
            var fuelType = context.MFuelTypes.FirstOrDefault(f => f.FuelTypeID == fuelTypeId);
            return fuelType != null ? fuelType.FuelTypeName : "Неизвестно";
        }

        private string GetOperatorName(TechAccountingDBEntities context, int? operatorId)
        {
            if (operatorId == null) return "Не указан";
            var user = context.MUsers.FirstOrDefault(u => u.UserID == operatorId);
            return user != null ? user.FullName : "Не указан";
        }

        private void btnAddFuel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var addWindow = new AddFuelWindow(_currentUserId);
                addWindow.Owner = Window.GetWindow(this);
                addWindow.FuelAdded += (s, args) =>
                {
                    LoadData();
                };
                addWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия окна: {ex.Message}", "Ошибка");
            }
        }
    }
}