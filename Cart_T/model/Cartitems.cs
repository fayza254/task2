using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cart_T.model
{
    public class Cartitems
    {
        [Key]
        public int IID { get; set; }

        public int IPID { get; set; }
        public int IAID { get; set; }
        public int Qauntity { get; set; }

        [ForeignKey("IPID")]
        public virtual Product Product { get; set; }

        [ForeignKey("IAID")]
        public virtual Cart Cart { get; set; }
    }
}