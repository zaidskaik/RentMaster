namespace RentMaster.Models
{
    public class RentalTransaction
    {
        public int Id { get; set; }

        // Foreign Keys
        public int EquipmentId { get; set; }// المفتاح الأجنبي للمعدة
        public int CustomerId { get; set; }// المفتاح الأجنبي للعميل
        public DateTime RentalDate { get; set; }// تاريخ بداية التأجير
        public DateTime ReturnDate { get; set; }// تاريخ الإرجاع المتوقع
        public decimal TotalPrice { get; set; }

        // Navigation Properties للوصول لبيانات العميل والمعدة بسهولة
        public Equipment Equipment { get; set; }
        public Customer Customer { get; set; }

        // منطق حساب السعر الإجمالي
        public void CalculateTotal(decimal dailyRate)
        {
            // حساب الفرق بالأيام
            int days = (ReturnDate - RentalDate).Days;
            if (days <= 0) days = 1; // حد أدنى يوم واحد
            TotalPrice = days * dailyRate;
        }
    }
}
