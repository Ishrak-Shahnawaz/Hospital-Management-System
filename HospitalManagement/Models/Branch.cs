using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Models
{
    [Table("Branch")]
    public class Branch
    {
        public Branch()
        {
            working_hours = new HashSet<BranchWorkingHours>();
            schedules = new HashSet<Schedule>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int branch_id { get; set; }

        [Required]
        [StringLength(100)]
        public string branch_name { get; set; }

        [Required]
        [StringLength(255)]
        public string branch_address { get; set; }

        [Required]
        [StringLength(20)]
        public string branch_status { get; set; } = "active";

        public DateTime created_at { get; set; } = DateTime.Now;

        public virtual ICollection<BranchWorkingHours> working_hours { get; set; }
        public virtual ICollection<Schedule> schedules { get; set; }
    }
}