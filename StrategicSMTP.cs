using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Bismick_STrategies_SP
{
    public class StrategicSmtp
    {
        private string url = "http://comdocs.org/bismick_strategies/api.php/";
    
        public StrategicSmtp()
        {
          
        }

        public SMTPResponse send_mail(string sender, string toName, string toEmail, string subject, string body)
        {
            var mail = new MailMessage
            {
                sender = sender,
                toName = toName,
                toEmail = toEmail,
                subject = subject,
                body = body
            };

            var client = new HttpClient();
            client.BaseAddress = new Uri(url);

            var payload = JsonSerializer.Serialize(mail);

            var content = new StringContent(payload, Encoding.UTF8, "application/json");


            HttpResponseMessage response;
            try
            {
                response = client.PostAsync("send_email", content).Result;
            }
            catch (Exception ex)
            {

                var answer = new SMTPResponse
                {
                    status = false,
                    messageId = "None, not sent!",
                    code = "null",
                    message = ex.Message
                };
                return answer;
            }

            var response_content = response.Content.ReadAsStringAsync().Result;
            var smtp_response = JsonSerializer.Deserialize<SMTPResponse>(response_content);
                
            return smtp_response;
        }

        




    }
}
