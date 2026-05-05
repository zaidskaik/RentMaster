namespace RentMaster.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }

        public List<RentalTransaction> RentalTransactions { get; set; }
        // العميل الواحد يمكنه القيام بعدة عمليات تأجير
    }
}
