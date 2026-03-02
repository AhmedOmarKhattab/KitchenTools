using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Kitchentools.Models
{
    public class productsviewmodel
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public string image { get; set; }
        public Nullable<int> ProductPrice { get; set; }
        public string storename { get; set; }
        public string des { get; set; }
        public Nullable<int> quantity { get; set; }
        public string cat { get; set; }
        public string mess { get; set; }
        public List<storModel> storModels { get; set; }

        public int user_Phone { get; set; }
        public string user_name { get; set; }
        public string user_city { get; set; }
        public string user_Password { get; set; }
        public string adress { get; set; }



        public string finishfatwra { get; set; }
        public Nullable<int> patientquantity { get; set; }
        public Nullable<int> total { get; set; }
        public string pname { get; set; }
        public Nullable<int> price { get; set; }
        public Nullable<int> hour { get; set; }
        public Nullable<int> minte { get; set; }
        public Nullable<int> userphone { get; set; }
    }
}