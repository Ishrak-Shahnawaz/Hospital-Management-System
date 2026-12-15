using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Models
{
    [Table("Patient")]
    public class Patient
    {
        public Patient()
        {
            Appointments = new HashSet<Appointment>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int patient_id { get; set; }

        [Required]
        [StringLength(100)]
        public string patient_name { get; set; }

        [Column(TypeName = "date")]
        public DateTime? patient_dob { get; set; }

        [StringLength(10)]
        public string patient_gender { get; set; }

        [StringLength(255)]
        public string patient_address { get; set; }

        [Required]
        [StringLength(150)]
        [EmailAddress]
        public string patient_email { get; set; }

        [StringLength(20)]
        public string patient_phone_number { get; set; }

        [Required]
        [StringLength(255)]
        public string patient_password_hash { get; set; }

        [Required]
        [StringLength(20)]
        public string patient_status { get; set; } = "active";

        public DateTime created_at { get; set; } = DateTime.Now;

        public virtual ICollection<Appointment> Appointments { get; set; }
    }
}