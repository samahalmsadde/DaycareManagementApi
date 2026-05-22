namespace DaycareManagementApi.Models
{
    public class Classroom
    {
        public int ClassroomId { get; set; }

        public string ClassroomName { get; set; } = string.Empty;

        public int Capacity { get; set; }

        public string AgeGroup { get; set; } = string.Empty;
    }
}