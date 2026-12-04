using Microsoft.AspNetCore.Mvc;

namespace SmsApiCall.Models
{
    public class ApiCallModel
    {
        public string accessHash { get; set; }  //example 1c738e0e-4f10-4299-bdaa-1cff6eb84908
        public string PhoneNumber { get; set; }  //example 5000248725
        public string PatternId { get; set; } //example ffa78efa-58ad-41e5-a37e-63eb5c76cf89 
        public string token1 { get; set; } // example علی احمدی
        public string token2 { get; set; } // example سفارش 12
        public string token3 { get; set; } // example RayganSMS
        public string RecNumber { get; set; } // example 09116665601
        public int Smsclass { get; set; } //حتما عدد 1 باشد 
    }
}
