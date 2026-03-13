using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bismick_STrategies_SP
{
    public class MailMessage
    {
        public string? sender {  get; set; }
        public string? subject { get; set; }
        public string? body {get; set; }
        public string? toName {get; set; }
        public string? toEmail {get; set; }

        public MailMessage() { }


        
    }
}
