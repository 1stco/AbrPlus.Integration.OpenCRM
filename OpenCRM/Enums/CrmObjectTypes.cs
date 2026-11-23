namespace AbrPlus.Integration.OpenCRM.Enums
{
    public enum CrmObjectTypes : int
    {
        //فرصت
        Opportunity = 1,
        //وظیفه
        Task = 2,
        //تماس تلفنی
        PhoneLog = 3,
        //یادداشت
        BusinessNote = 4,
        //فاکتور فروش
        Invoice = 5,
        //فایل
        File = 6,
        //پیش فاکتور
        Quote = 8,
        //دریافت
        Receipt = 9,
        //قرار ملاقات
        Appointment = 10,
        //قرارداد
        Contract = 11,
        //فرم
        Form = 13,
        //درخواست پشتیبانی
        Ticket = 14,
        //فاکتور خرید
        PurchaseInvoice = 15,
        //فاکتور برگشت از خرید
        ReturnPurchaseInvoice = 16,
        //فاکتور برگشت از فروش
        ReturnSaleInvoice = 17,
        //پیش فاکتور خرید
        PurchaseQuote = 18,
        //رسید انبار
        EnterInventoryTransaction = 19,
        //حواله انبار
        ExitInventoryTransaction = 20,
        //رسید موجودی اولیه
        InitialStockInventoryTransaction = 21,
        //حواله خروج از انبار محصول خراب
        DisposeInventoryTransaction = 22,
        //پرداخت
        Payment = 23,
        //هویت
        Identity = 24,
        //سفر مشتری
        Journey = 25,
        //سفارش فروش
        Order = 26,
        //سفارش خرید
        PurchaseOrder = 27,
        //قلم کالا
        ProductItem = 28,
        //پروژه
        Project = 29,
        //مکاتبه
        Message = 30,
        //سند
        Document = 31,
    }
}
