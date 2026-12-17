using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Models
{
    [Table("Schedule")]
    public class Schedule
    {
        public Schedule()
        {
            Appointments = new HashSet<Appointment>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int schedule_id { get; set; }

        [Index("IX_Doctor_Branch_Date_Slot", 1, IsUnique = true)]
        public int doctor_id { get; set; }

        [Index("IX_Doctor_Branch_Date_Slot", 2, IsUnique = true)]
        public int branch_id { get; set; }

        [Index("IX_Doctor_Branch_Date_Slot", 3, IsUnique = true)]
        [Column(TypeName = "date")]
        public DateTime schedule_date { get; set; }

        [Index("IX_Doctor_Branch_Date_Slot", 4, IsUnique = true)]
        public int slot_number { get; set; }

        public TimeSpan schedule_start_time { get; set; }
        public TimeSpan schedule_end_time { get; set; }

        [Required]
        [StringLength(20)]
        public string schedule_status { get; set; } = "available";

        public DateTime created_at { get; set; } = DateTime.Now;

        [ForeignKey("doctor_id")]
        public virtual Doctor Doctor { get; set; }

        [ForeignKey("branch_id")]
        public virtual Branch Branch { get; set; }

        public virtual ICollection<Appointment> Appointments { get; set; }
    }
}