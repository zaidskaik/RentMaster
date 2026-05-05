namespace RentMaster.Models
{
    public class Equipment
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal DailyRate { get; set; }
        public bool IsAvailable { get; set; } = true;// حالة التوافر (افتراضياً متاحة)

        // Navigation Property: يمثل العلاقة (1 to Many)
        // المعدة الواحدة قد تظهر في سجلات تأجير كثيرة عبر الزمن
        public List<RentalTransaction> RentalTransaction { get; set; }
        public void UpdateStatus(bool status) => IsAvailable = status;
        
    }
}
