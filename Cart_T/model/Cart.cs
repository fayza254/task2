using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cart_T.model
{
    public class Cart
    {
        [Key]
        public int AID { get; set; }

        public int ACID { get; set; }
        public int T_price { get; set; }

        [ForeignKey("ACID")]
        public virtual Customer Customer { get; set; }

        public virtual ICollection<Cartitems> CartItems { get; set; }
    }
}