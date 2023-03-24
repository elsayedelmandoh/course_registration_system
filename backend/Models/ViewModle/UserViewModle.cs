using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Registration.Models.ViewModle
{
    public class UserViewModle
    {
        public string user_name { get; set; }
        public int user_id { get; set; }
        public string user_phone { get; set; }
        public string user_level { get; set; }
        public string user_type_id { get; set; }
        public string user_password { get; set; }
        public string user_email { get; set; }
    }
}