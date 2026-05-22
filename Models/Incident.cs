namespace DaycareManagementApi.Models
{
    public class Incident
    {
        public int IncidentId { get; set; }

        public int ChildId { get; set; }

        public string Description { get; set; } = string.Empty;

        public DateTime IncidentDate { get; set; }
    }
}