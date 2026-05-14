using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
namespace VendingNetwork.API.Controllers
{
    public class WorkOrder
    {
        public int MachineId { get; set; }
        public int? EmployeeId { get; set; }
        public DateTime ScheduledDate { get; set; }
        public string Status { get; set; } = "Новая";
        public string Priority { get; set; } = "Обычный";
        public string Description { get; set; } = "";
    }
    [ApiController]
    [Route("api/[controller]")]
    public class WorkOrdersController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            var start = DateTime.Now.AddDays(-(int)DateTime.Now.DayOfWeek + 1);
            var end = start.AddDays(7);
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(@"
                SELECT wo.*, vm.model_name, u.full_name as employee_name
                FROM workorders wo
                JOIN vendingmachines vm ON wo.machine_id = vm.id
                LEFT JOIN users u ON wo.employee_id = u.id
                WHERE wo.scheduled_date BETWEEN @start AND @end", conn);
            cmd.Parameters.AddWithValue("@start", start);
            cmd.Parameters.AddWithValue("@end", end);
            var list = new List<object>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new
                {
                    id = reader.GetInt32("id"),
                    title = $"{reader.GetString("model_name")} — {reader.GetString("status")}",
                    start = reader.GetDateTime("scheduled_date").ToString("yyyy-MM-dd"),
                    color = reader.GetString("priority") == "Авария" ? "#dc3545" : "#0d6efd"
                });
            }
            return Ok(list);
        }
        [HttpPost("assign")]
        public IActionResult AssignTask([FromBody] WorkOrder order)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            if (order.EmployeeId.HasValue)
            {
                var dailyCheck = new MySqlCommand(@"
                    SELECT COUNT(*) FROM workorders 
                    WHERE employee_id = @emp AND DATE(scheduled_date) = DATE(@date)", conn);
                dailyCheck.Parameters.AddWithValue("@emp", order.EmployeeId);
                dailyCheck.Parameters.AddWithValue("@date", order.ScheduledDate);
                if (Convert.ToInt32(dailyCheck.ExecuteScalar()) >= 4)
                    return BadRequest(new { error = "Перегрузка: у сотрудника уже 4 задачи на этот день" });
            }
            if (order.Priority == "Авария")
                order.ScheduledDate = DateTime.Now.Date;
            var cmd = new MySqlCommand(@"
                INSERT INTO workorders (machine_id, employee_id, scheduled_date, status, priority, description)
                VALUES (@mid, @emp, @date, @status, @priority, @desc)", conn);
            cmd.Parameters.AddWithValue("@mid", order.MachineId);
            cmd.Parameters.AddWithValue("@emp", order.EmployeeId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@date", order.ScheduledDate);
            cmd.Parameters.AddWithValue("@status", order.Status);
            cmd.Parameters.AddWithValue("@priority", order.Priority);
            cmd.Parameters.AddWithValue("@desc", order.Description ?? "");
            cmd.ExecuteNonQuery();

            return Ok(new { message = "Заявка создана" });
        }
    }
}