using Bismick_Strategies_SP;

namespace Bismick_STrategies_SP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var smtp_client = new StrategicSmtp();

           // var response = smtp_client.send_mail("Lef", "Bis", "221276904@mywsu.ac.za", "We getting it going right now",
           //     "<!DOCTYPE html>\r\n<html lang=\"en\">\r\n<head>\r\n    <meta charset=\"UTF-8\">\r\n    <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">\r\n    <title>My Complex Page</title>\r\n    <style>\r\n        /* Basic styling */\r\n        body {\r\n            font-family: Arial, sans-serif;\r\n            background-color: #f9f9f9;\r\n            margin: 0;\r\n            padding: 0;\r\n        }\r\n        .container {\r\n            max-width: 800px;\r\n            margin: 0 auto;\r\n            padding: 20px;\r\n            background-color: #fff;\r\n            box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);\r\n        }\r\n        .responsive {\r\n            padding: 0 6px;\r\n            float: left;\r\n            width: 24.99999%;\r\n        }\r\n        @media only screen and (max-width: 700px) {\r\n            .responsive {\r\n                width: 49.99999%;\r\n                margin: 6px 0;\r\n            }\r\n        }\r\n        @media only screen and (max-width: 500px) {\r\n            .responsive {\r\n                width: 100%;\r\n            }\r\n        }\r\n        .clearfix:after {\r\n            content: \"\";\r\n            display: table;\r\n            clear: both;\r\n        }\r\n        .gallery {\r\n            border: 1px solid #ccc;\r\n        }\r\n        .gallery:hover {\r\n            border: 1px solid #777;\r\n        }\r\n        .gallery img {\r\n            width: 100%;\r\n            height: auto;\r\n        }\r\n        .desc {\r\n            padding: 15px;\r\n            text-align: center;\r\n        }\r\n    </style>\r\n</head>\r\n<body>\r\n    <div class=\"container\">\r\n        <h1>Welcome to My Complex Page</h1>\r\n        <p>This is an extended example of an HTML page.</p>\r\n        <div class=\"responsive\">\r\n            <div class=\"gallery\">\r\n                <a target=\"_blank\" href=\"https://via.placeholder.com/800x600\">\r\n                    <img src=\"https://via.placeholder.com/400x300\" alt=\"Placeholder Image\">\r\n                </a>\r\n                <div class=\"desc\">Beautiful scenery</div>\r\n            </div>\r\n        </div>\r\n        <!-- Add more responsive image gallery items here -->\r\n        <div class=\"clearfix\"></div>\r\n    </div>\r\n</body>\r\n</html>\r\n");

            // Console.WriteLine(response.status);
           // Console.WriteLine(response);
            Console.WriteLine("now going for the the id extractor");
            Console.Write("enter id number: ");
            string? id_number = Console.ReadLine();

            var ID = new SAId();
            var extract = ID.extract(id_number);

            if (extract is IdExtract) 
            {
                Console.WriteLine((IdExtract)extract);
            }
            else
            {
                Console.WriteLine((IdExtract_Error)extract);
            }


        }
    }
}
