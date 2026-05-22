namespace DaycareManagementApi.Models
{
    public class DailyReport
    {
        public int DailyReportId { get; set; }

        public int ChildId { get; set; }

        public string Notes { get; set; } = string.Empty;

        public DateTime ReportDate { get; set; }
    }
}