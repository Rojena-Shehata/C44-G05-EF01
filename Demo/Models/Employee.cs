using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public enum Grade
{
    A=1, B, C,D, E

}
namespace Demo.Models
{
    //By Convention
   // [Table("EmployeeTable")]//to change table name
    public class Employee
    {
        [Key]//=>primaryKey
        public int Id { get; set; } //Id,EmployeeId=>primary key, Identity(1,1)
        [MaxLength(50)]
        [Column(TypeName ="varchar")]
        [MinLength(5)]
        [StringLength(50,MinimumLength =5,ErrorMessage ="Error")]
        [Length(5,50,ErrorMessage ="")]
        public string? Name { get; set; } //nvarchar(max), nullable
        [Required]//don't accept null
        [DataType(DataType.Currency )]
        [DefaultValue(5000)]
        public decimal Salary { get; set; }
        [Range(18,60)]
        [AllowedValues(24,25,26,27)]
        [DeniedValues(27,13)]
        public int Age { get; set; }

        [EmailAddress]
        public String Email { get; set; }
        [NotMapped]
        public int Test { get; set; }
        //[RegularExpression("")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public Grade Grade { get; set; }



    }
}
