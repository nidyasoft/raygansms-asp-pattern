namespace SmsApiCall.Models
{
    public class SendSmsModel
    {
        public string AccessHash { get; set; }  //example 1c738e0e-4f10-4299-bdaa-1cff6eb84908
        public string PhoneNumber { get; set; }  //example 5000248725
        public string PatternId { get; set; } //example ffa78efa-58ad-41e5-a37e-63eb5c76cf89 
        public string token1 { get; set; } // example علی احمدی
        public string token2 { get; set; } // example سفارش 12
        public string token3 { get; set; } // example RayganSMS
        public string[] Mobiles { get; set; } // آرایه ای از شماره موبایل ها برای ارسال پیام
        public string UserGroupID { get; set; } // example 09116665601
        public long SendDateInTimeStamp { get; set; } //حتما عدد 1 باشد 

        public string username { get; set; }
        public string password { get; set; }
    }
}
