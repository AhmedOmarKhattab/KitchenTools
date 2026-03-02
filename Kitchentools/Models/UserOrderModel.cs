using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Kitchentools.Models
{
    public class UserOrderModel
    {
        public List<orderModel> orderModels { get; set; }
        public string storename { get; set; }
        public int total { get; set; }
        public Nullable<int> totalprice { get; set; }
        public int count { get; set; }

        public int user_Phone { get; set; }
        public string user_name { get; set; }
        public string user_city { get; set; }
        public string user_Password { get; set; }
        public string adress { get; set; }


    }
}