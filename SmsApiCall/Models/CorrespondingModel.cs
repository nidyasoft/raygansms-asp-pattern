namespace SmsApiCall.Models
{
    public class CorrespondingModel
    {
        public string AccessHash { get; set; }  //example 1c738e0e-4f10-4299-bdaa-1cff6eb84908
        public string PhoneNumber { get; set; }  //example 5000248725
        public string PatternId { get; set; } //example ffa78efa-58ad-41e5-a37e-63eb5c76cf89 
        public string UserGroupID { get; set; } // example 09116665601

        public string username { get; set; }
        public string password { get; set; }
        public List<CorrespondingModelList> CorrespondingList { get; set; }
    }
}

