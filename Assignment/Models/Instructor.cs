using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Models
{
    public class Instructor
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int InstructorId { get; set; }
        public string Name { get; set; }
        public decimal? Bouns { get; set; }
        [DataType(DataType.Currency)]
        public decimal Salary { get; set; }
        [DataType(DataType.Currency)]
        public decimal HourRate { get; set; }
        public string? Address { get; set; }




    }
}
