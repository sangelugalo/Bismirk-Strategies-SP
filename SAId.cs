using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Bismick_Strategies_SP
{
    public class IdExtract
    {
        public string? Year { get; set; }
        public string? Month { get; set; }
        public string? Day { get; set; }
        public string? Gender { get; set; }
        public string? Citizenship { get; set; }
        public int? Age { get; set; }
        public bool? status { get; set; }


        public override string ToString()
        {
            return "Date of Birth: " + Day + " " + Month + " " + Year +
                    "\nCitizenship: " + Citizenship +
                    "\nAge: " + Age +
                    "\nGender: " + Gender;
        }
    }
    public class IdExtract_Error
    {
        public bool? status { get; set; }
        public string? Error { get; set; }

        public override string ToString()
        {
            return "Error: " + Error;
        }
    }

    public class SAId
    {
        public object extract(string id)
        {

            if (string.IsNullOrWhiteSpace(id))
                return new IdExtract_Error
                {
                    status = false,
                    Error = "ID cannot be empty!"
                };

            string url = "http://comdocs.org/bismick_strategies/api.php/full_id/";

            var client = new HttpClient();
            client.BaseAddress = new Uri(url);

            var payload = JsonSerializer.Serialize(id);

            var content = new StringContent(payload, Encoding.UTF8, "application/json");

            HttpResponseMessage response;
            try
            {
                response = client.PostAsync(id, content).Result;
            }
            catch (Exception ex)
            {

                return new IdExtract_Error
                {
                    status = false,
                    Error = "error connecting to Id extraction endpoint:  " + ex.Message
                };
            }

            object? result;


            var response_content = response.Content.ReadAsStringAsync().Result;

            if ((int)response.StatusCode == 200)
            {
                result = JsonSerializer.Deserialize<IdExtract>(response_content);
            }
            else
            {
                result = JsonSerializer.Deserialize<IdExtract_Error>(response_content);
            }
            
            return result;
        }
    }
}
