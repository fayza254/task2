using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cart_T.model
{
    public class Product
    {
        [Key]
        public int PID { get; set; }
        public string Pname { get; set; }
        public string Pdescription { get; set; }
        public int Price { get; set; }
        public int InStockQuantity { get; set; }
    }
}
