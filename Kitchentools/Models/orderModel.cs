using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Kitchentools.Models
{
    public class orderModel
    {
        public int Id { get; set; }
        public string productid { get; set; }
        public string date { get; set; }
        public string finishfatwra { get; set; }
        public string image { get; set; }

        public Nullable<int> patientquantity { get; set; }
        public Nullable<int> total { get; set; }
        public string pname { get; set; }
        public Nullable<int> price { get; set; }
        public Nullable<int> hour { get; set; }
        public Nullable<int> minte { get; set; }
        public Nullable<int> userphone { get; set; }
        public string storename { get; set; }
    }
}