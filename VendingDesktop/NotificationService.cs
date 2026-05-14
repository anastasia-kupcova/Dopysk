using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using VendingDesktop.Services;

namespace VendingDesktop
{
    public class NotificationService
    {
        private ApiService _api;
        private Timer _timer;
        private HashSet<string> _notified = new HashSet<string>();

        public NotificationService(ApiService api)
        {
            _api = api;
        }

        public void StartMonitoring()
        {
            _timer = new Timer();
            _timer.Interval = 30000; // Каждые 30 секунд
            _timer.Tick += async (s, e) => await CheckAll();
            _timer.Start();
        }

        public void StopMonitoring()
        {
            _timer?.Stop();
        }

        private async Task CheckAll()
        {
            await CheckLowStock();
            await CheckMachineIssues();
            await CheckOverdueMaintenance();
        }

        private async Task CheckLowStock()
        {
            try
            {
                var products = await _api.Get<List<dynamic>>("api/Products");
                if (products == null) return;

                foreach (var product in products)
                {
                    int id = product.productID;
                    string name = product.productName;
                    int current = product.currentQuantity;
                    int minStock = product.minStockLevel;

                    if (current <= minStock)
                    {
                        string key = $"stock_{id}";
                        if (!_notified.Contains(key))
                        {
                            ToastManager.Show($"⚠️ Внимание! Заканчивается товар: {name} (осталось {current} шт., минимальный запас {minStock} шт.)", ToastType.Warning);
                            _notified.Add(key);
                        }
                    }
                    else
                    {
                        _notified.Remove($"stock_{id}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка проверки товаров: {ex.Message}");
            }
        }

        private async Task CheckMachineIssues()
        {
            try
            {
                var machines = await _api.Get<List<dynamic>>("api/Machines");
                if (machines == null) return;

                foreach (var machine in machines)
                {
                    int id = machine.machineID;
                    string location = machine.location;
                    int statusId = machine.statusID;

                    if (statusId == 2) // Вышел из строя
                    {
                        string key = $"broken_{id}";
                        if (!_notified.Contains(key))
                        {
                            ToastManager.Show($"❌ КРИТИЧЕСКАЯ ОШИБКА: ТА в {location} вышел из строя! Требуется срочный ремонт.", ToastType.Critical);
                            _notified.Add(key);
                        }
                    }
                    else if (statusId == 3) // На обслуживании
                    {
                        string key = $"maintenance_{id}";
                        if (!_notified.Contains(key))
                        {
                            ToastManager.Show($"🔧 ТА в {location} находится на техническом обслуживании", ToastType.Info);
                            _notified.Add(key);
                        }
                    }
                    else if (statusId == 1) // Работает
                    {
                        _notified.Remove($"broken_{id}");
                        _notified.Remove($"maintenance_{id}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка проверки ТА: {ex.Message}");
            }
        }

        private async Task CheckOverdueMaintenance()
        {
            try
            {
                var machines = await _api.Get<List<dynamic>>("api/Machines");
                if (machines == null) return;

                DateTime today = DateTime.Today;

                foreach (var machine in machines)
                {
                    int id = machine.machineID;
                    string location = machine.location;
                    DateTime? nextMaintenance = null;

                    try
                    {
                        if (machine.nextMaintenanceDate != null)
                            nextMaintenance = Convert.ToDateTime(machine.nextMaintenanceDate);
                    }
                    catch { }

                    if (nextMaintenance.HasValue && nextMaintenance.Value.Date < today)
                    {
                        string key = $"overdue_{id}";
                        if (!_notified.Contains(key))
                        {
                            int days = (today - nextMaintenance.Value.Date).Days;
                            ToastManager.Show($"⚠️ Внимание! ТА в {location} просрочено ТО на {days} дней (должно быть до {nextMaintenance.Value:dd.MM.yyyy})", ToastType.Warning);
                            _notified.Add(key);
                        }
                    }
                    else
                    {
                        _notified.Remove($"overdue_{id}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка проверки ТО: {ex.Message}");
            }
        }
    }
}