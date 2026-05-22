namespace DaycareManagementApi.Models
{
    public class Educator
    {
        public int EducatorId { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public int ClassroomId { get; set; }
    }
}