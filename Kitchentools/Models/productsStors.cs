using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Kitchentools.Models
{
    public class productsStors
    {
        public List<productsviewmodel> productsviewmodel { get; set; }
        public int Id { get; set; }
        public string storeName { get; set; }
        public string city { get; set; }
        public string government { get; set; }
        public string storeAdress { get; set; }
        public string storePhone { get; set; }
        public string ModerName { get; set; }
        public string password { get; set; }
        public string ProductName { get; set; }
        public string image { get; set; }
        public Nullable<int> ProductPrice { get; set; }
        public string storename { get; set; }
        public string des { get; set; }
        public Nullable<int> quantity { get; set; }
        public string cat { get; set; }
    }
}