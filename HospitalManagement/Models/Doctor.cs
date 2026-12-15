using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Models
{
    [Table("Doctor")]
    public class Doctor
    {
        public Doctor()
        {
            Schedules = new HashSet<Schedule>();
            Appointments = new HashSet<Appointment>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int doctor_id { get; set; }

        [Required]
        [StringLength(100)]
        public string doctor_name { get; set; }

        [Required]
        [StringLength(100)]
        public string doctor_specialty { get; set; }

        [StringLength(255)]
        public string doctor_qualification { get; set; }

        [Column(TypeName = "date")]
        public DateTime? doctor_dob { get; set; }

        [StringLength(10)]
        public string doctor_gender { get; set; }

        [StringLength(255)]
        public string doctor_address { get; set; }

        [Required]
        [StringLength(150)]
        [EmailAddress]
        public string doctor_email { get; set; }

        [StringLength(20)]
        public string doctor_phone_number { get; set; }

        [Required]
        [StringLength(255)]
        public string doctor_password_hash { get; set; }

        [Required]
        [StringLength(20)]
        public string doctor_status { get; set; } = "active";

        public DateTime created_at { get; set; } = DateTime.Now;

        public virtual ICollection<Schedule> Schedules { get; set; }
        public virtual ICollection<Appointment> Appointments { get; set; }
    }
}