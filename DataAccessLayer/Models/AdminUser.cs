using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class AdminUser
    {
        [Key]
        public int Id {  get; set; }
        [EmailAddress]
        [Required]
        [StringLength(25)]
        public string EmailId { get; set; }
        [Required]
        [StringLength (15)]
        [DataType(DataType.Password)]
        public string pasword {  get; set; }
    }
}
