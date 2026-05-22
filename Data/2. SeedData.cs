using DaycareManagementApi.Models;

namespace DaycareManagementApi.Data
{
    public static class SeedData
    {
        public static List<Child> Children => new()
        {
            new Child
            {
                ChildId = 1,
                FirstName = "Adam",
                LastName = "Smith",
                Age = 4,
                Gender = "Male",
                Allergies = "Peanuts",
                ParentId = 1,
                ClassroomId = 1
            },

            new Child
            {
                ChildId = 2,
                FirstName = "Lina",
                LastName = "Brown",
                Age = 5,
                Gender = "Female",
                Allergies = "None",
                ParentId = 2,
                ClassroomId = 1
            }
        };
    }
}