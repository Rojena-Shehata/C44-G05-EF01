using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Models
{
    public class Course
    {
        public int Id { get; set; }
        [DataType(DataType.Duration)]
        [Column(TypeName = "decimal(5,2)")]      
        public decimal DurationInHours { get; set; }
        [Required]
        [Length(2,30)]
        public string Name { get; set; }
        public string Description { get; set; }


    }
}
