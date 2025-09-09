using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Models
{
    public class Student
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(15)]
        public string FName { get; set; }
        [MaxLength(15)]
        [Required]
        public string LName { get; set; }
        public string? Address { get; set; }
        [Range(19,28)]
        public int Age { get; set; }



    }
}
