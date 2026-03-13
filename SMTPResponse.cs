using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bismick_STrategies_SP
{
    public class SMTPResponse
    {
        public string? code { set; get; }
        public string? message { set; get; }
        public string? messageId { set; get; }
        public bool? status { set; get; }

        public override string ToString()
        {
            
            return "status: " + status + " \nmessageId: " + messageId + "\ncode: " + code + "\nmessage: " + message;
        }
    }
}
