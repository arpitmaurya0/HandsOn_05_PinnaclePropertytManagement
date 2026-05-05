using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class UserDetail
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(35)]
        public string FirstName { get; set; }
        [Required]
        [StringLength(35)]
        public string LastName { get; set; }
        [Required]
        [EmailAddress]
        [StringLength(50)]
        public string EmailId {  get; set; }
        [Required]
        [StringLength(15)]
        public string MaxBudget { get; set;}
        [Required]
        [StringLength(10)]
        public string Phone {  get; set; }
        [Required]
        [StringLength(35)]
        public string Location {  get; set; }
        [Required]
        [StringLength(35)]
        public string PropertyType { get; set; }


    }
}
