namespace DaycareManagementApi.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }

        public int ParentId { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; }
    }
}