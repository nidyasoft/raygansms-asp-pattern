using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using SmsApiCall.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace SmsApiCall.Controllers
{
    public class TestRayganSmsApi : Controller
    {
        //static HttpClient client = new HttpClient();
        public IActionResult Index()
        {
            return View();
        }

        #region send Authentication Sms Api with Url (Get method)
        public async Task<IActionResult> SendPatternWithUrlGetMethod([Bind("accessHash,PhoneNumber,PatternId," +
            "token1,token2,token3,RecNumber,Smsclass")] ApiCallModel model)
        {
            if (ModelState.IsValid)
            {
                //for get result  data from previous controller
                if (model.accessHash != null)
                //for send data from controller to view
                {
                    var resultCode = -1;
                    var client = new HttpClient();
                    var url = "https://smspanel.trez.ir/SendPatternWithUrl.ashx" +
                    $"?accessHash={model.accessHash}" +
                    $"&PhoneNumber={model.PhoneNumber}" +
                    $"&PatternId={model.PatternId}" +
                    $"&token1={model.token1}" +
                    $"&token2={model.token2}" +
                    $"&token3={model.token3}" +
                    $"&RecNumber={model.RecNumber}" +
                    $"&Smsclass={model.Smsclass}";



                    var response = client.GetAsync(url).Result; // response.requestmessage.method
                    if (response.IsSuccessStatusCode)
                    {
                        var result = response.Content.ReadAsStringAsync().Result;

                        resultCode = int.Parse(result);
                        TempData["SmsResult"] = result;
                    }
                }
                ViewBag.Result = TempData["SmsResult"];
            }

            return View();
        }
        #endregion

        #region send Authentication Sms Api with Url (Post method)
        public async Task<IActionResult> SendPatternWithUrlPostMethod()
        {
            //for get result  data from previous controller
            if (TempData.ContainsKey("SmsResult"))
                //for send data from controller to view
                ViewBag.Result = TempData["SmsResult"];

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SendPatternWithUrlPostMethod([Bind("accessHash,Mobile,PatternId" +
            ",token1,token2,token3")] ApiCallPostModel model)
        {
            var resultCode = -1;
            if (ModelState.IsValid)
            {
                var client = new HttpClient();
                var url =
                   "https://smspanel.trez.ir/SendPatternCodeWithUrl.ashx" +
                   $"?accessHash={model.accessHash}" +
                   $"&Mobile={model.Mobile}" +
                   $"&PatternId={model.PatternId}" +
                   $"&token1={model.token1}" +
                   $"&token2={model.token2}" +
                   $"&token3={model.token3}";


                var response = client.GetAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    resultCode = int.Parse(result); //result;
                    TempData["SmsResult"] = result;
                }
                return RedirectToAction("SendPatternWithUrlPostMethod");


            }

            return View();
        }
        #endregion

        // RestFull
        #region send sms Api ( post method ) 
        public async Task<IActionResult> SendPatternSmsWithUrlPostMethod()
        {
            //for get result  data from previous controller
            if (TempData.ContainsKey("SmsResult"))
                //for send data from controller to view
                ViewBag.Result = TempData["SmsResult"];

            return View();
        }
        // https://smspanel.trez.ir/SendPatternWithPost.aspx
        [HttpPost]
        public async Task<IActionResult> SendPatternSmsWithUrlPostMethod([Bind("accessHash,PhoneNumber," +
            "PatternId,token1,token2,token3,RecNumber,Smsclass")] ApiCallModel model)
        {
            var resultCode = -1;
            if (ModelState.IsValid)
            {
                var client = new HttpClient();
                var url = "https://smspanel.trez.ir/SendPatternWithPost.ashx";
                var formContent = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    { "accessHash",model.accessHash},
                    { "PhoneNumber", model.PhoneNumber},
                    { "PatternId" , model.PatternId },
                    { "token1",model.token1 },
                    { "token2",model.token2 },
                    { "token3",model.token3 },
                    { "RecNumber",model.RecNumber },
                    { "Smsclass","1" },
            });

                var response = client.PostAsync(url, formContent).Result;

                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    resultCode = int.Parse(result); //result;
                    TempData["SmsResult"] = result;
                }
                return RedirectToAction("SendPatternSmsWithUrlPostMethod");


            }

            return View();
        }
        #endregion

        #region Send Group sms

        public IActionResult SendMessageGroupWithPostMethodResult()
        {
            //for get result  data from previous controller
            if (TempData.ContainsKey("SmsResult"))
            {
                //for send data from controller to view
                ViewBag.Resultcode = TempData["SmsResultcode"];
                ViewBag.ResultSuccess = TempData["SmsResultIsSuccessful"];
                ViewBag.Message = TempData["Message"];
            }

            return View();
        }

        [HttpPost]
        public IActionResult SendMessageGroupWithPostMethodResult([Bind("AccessHash," +
            "PhoneNumber,PatternId,token1,token2,token3,Mobiles,UserGroupID," +
            "SendDateInTimeStamp,username,password")] SendSmsModel model)
        {
            string username = model.username;
            string password = model.password;
            var result = new SendMessageGroupWithPostMethodResult { IsSuccessful = false, Code = -1 };
            model.Mobiles = new string[] { "09110000000", "09110000000", "09110000000" };

            var client = new HttpClient();
            var obj = new
            {
                AccessHash = model.AccessHash,
                PhoneNumber = model.PhoneNumber,
                PatternId = model.PatternId,
                token1 = model.token1,
                token2 = model.token2,
                token3 = model.token3,
                Mobiles = model.Mobiles,
                UserGroupID = model.UserGroupID,
                SendDateInTimeStamp = model.SendDateInTimeStamp,
            };
            var url = "https://smspanel.trez.ir/api/smsApiWithPattern/SendMessage";
            string plainText = username + ":" + password;
            string token = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(plainText));
            client.DefaultRequestHeaders.Add("Authorization", $"Basic {token}");
            var objectStr = JsonConvert.SerializeObject(obj);
            var content = new StringContent(objectStr, Encoding.UTF8, "application/json");
            var response = client.PostAsync(url, content).Result;
            if (response.IsSuccessStatusCode)
            {
                var resultString = response.Content.ReadAsStringAsync().Result;
                var rs = JsonConvert.DeserializeObject<ResultModel>(resultString);
                result.IsSuccessful = true;
                result.Code = rs.Code;
                TempData["Message"] = rs.Message;
            }
            //for send result data from this controller to next controller 
            TempData["SmsResult"] = true;
            TempData["SmsResultcode"] = result.Code;
            TempData["SmsResultIsSuccessful"] = result.IsSuccessful;
            return RedirectToAction("SendMessageGroupWithPostMethodResult");
        }

        #endregion

        #region send Activation code with sms
        public IActionResult SendMessageActivationWithPattern()
        {
            //for get result  data from previous controller
            if (TempData.ContainsKey("SmsResult"))
            {
                //for send data from controller to view
                ViewBag.SmsResult = TempData["SmsResult"];
            }

            return View();
        }

        [HttpPost]
        public IActionResult SendMessageActivationWithPattern([Bind("AccessHash," +
            "PatternId,token1,token2,token3,Mobile,UserGroupID," +
            "SendDateInTimeStamp,username,password")] ActivationCodeModel model)
        {
            string username = model.username; 
            string password = model.password; 

            var client = new HttpClient();
            var obj = new
            {
                AccessHash = model.AccessHash,
                PatternId = model.PatternId,
                token1 = model.token1,
                token2 = model.token2,
                token3 = model.token3,
                Mobile = model.Mobile,
                UserGroupID = model.UserGroupID,
                SendDateInTimeStamp = model.SendDateInTimeStamp,
            };
            var url = "https://smspanel.trez.ir/api/smsApiWithPattern/SendCode";
            string plainText = username + ":" + password;
            string token = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(plainText));
            client.DefaultRequestHeaders.Add("Authorization", $"Basic {token}");
            var objectStr = JsonConvert.SerializeObject(obj);
            var content = new StringContent(objectStr, Encoding.UTF8, "application/json");
            var response = client.PostAsync(url, content).Result;
            if (response.IsSuccessStatusCode)
            {
                var result = response.Content.ReadAsStringAsync().Result;
                TempData["SmsResult"] = result;
            }
            return RedirectToAction("SendMessageActivationWithPattern");
        }
        #endregion

        #region send corresponding sms
        public IActionResult SendCorrespondingMessage()
        {
            //for get result  data from previous controller
            if (TempData.ContainsKey("SmsResult"))
            {
                //for send data from controller to view
                ViewBag.SmsResult = TempData["SmsResult"];
            }

            return View();
        }
        // https://smspanel.trez.ir/api/smsApiWithPattern/SendCorrespondingMessage
        [HttpPost]
        public IActionResult SendCorrespondingMessage([Bind("AccessHash," +
            "PhoneNumber,UserGroupID,PatternId,username,password")] CorrespondingModel model)
        {
            string username = model.username;
            string password = model.password;

            var CorrespondingList = new List<CorrespondingModelList>()
            {
                new CorrespondingModelList(){Id="1",Mobile="09113113964",
                    token1="first user",token2="1",token3="trez"},
                new CorrespondingModelList(){Id="2",Mobile="09025298534",
                    token1="tow user",token2="2",token3="trez"},
            };
            model.CorrespondingList = CorrespondingList;     
            var client = new HttpClient();
            var obj = new
            {
                AccessHash = model.AccessHash,
                PatternId = model.PatternId,
                UserGroupID = model.UserGroupID,
                PhoneNumber = model.PhoneNumber,
                RecipientsMessage = model.CorrespondingList,
            };
            var url = "https://smspanel.trez.ir/api/smsApiWithPattern/SendCorrespondingMessage";
            string plainText = username + ":" + password;
            string token = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(plainText));
            client.DefaultRequestHeaders.Add("Authorization", $"Basic {token}");
            var objectStr = JsonConvert.SerializeObject(obj);
            var content = new StringContent(objectStr, Encoding.UTF8, "application/json");
            var response = client.PostAsync(url, content).Result;
            if (response.IsSuccessStatusCode)
            {
                var result = response.Content.ReadAsStringAsync().Result;
                TempData["SmsResult"] = result;
            }
            return RedirectToAction("SendCorrespondingMessage");
        }
        #endregion
    }
}
