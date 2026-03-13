using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Bismick_STrategies_SP
{
    internal class PaymentData
    {
        public string? service {  get; set; }
        public string? api_key { get; set; }
        public string? email { get; set; }
        public decimal? amount { get; set; }
        public string? reference { get; set; }

    }
    public class StrategicPaymentClient
    {
        private string api_key {  get; set; }
        private string service { get; set; }
        private string url { get; set; }
        public StrategicPaymentClient(string key) {
            this.api_key = key;
            this.service = "make_payment";
            this.url = "http://comdocs.net/bismick_strategies_sp/api/v1.5/";
        }

        internal class PaymentResponse
        {
            internal class Data
            {
                public string? authorization_url { get; set; }
                public string? access_code { get; set; }
                public string? reference { get; set; }

            }

            public bool? status { get; set; }
            public Data? data {  get; set; }
            public string? Error { get; set; }

            

        }



        public object make_payment(string email, decimal amount, string reference )
        {
            //Unpack the data object from json to continue
            var data = new PaymentData
            {
                service = this.service,
                api_key = this.api_key,
                email = email,
                amount = amount,
                reference = reference
            };

            var client = new HttpClient();
            client.BaseAddress = new Uri(url);

            var payload = JsonSerializer.Serialize(data);
            var content = new StringContent(payload, Encoding.UTF8, "application/json");

            HttpResponseMessage response;

            try
            {
                response = client.PostAsync("index.php", content).Result;
            }
            catch (Exception ex)
            {

                var answer = new PaymentResponse
                {
                    status = false,
                    //data.
                };
            }
            return null;
        }


    }
}
