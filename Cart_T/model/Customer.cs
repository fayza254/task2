using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace Cart_T.model
{
    public class Customer
    {
        [Key]
        public int CID { get; set; }
        public string Cname { get; set; }
        public string Cpassword { get; set; }
    }
}
