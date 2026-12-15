using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Models
{
    [Table("Appointment")]
    public class Appointment
    {
        public Appointment()
        {
            MedicalNotes = new HashSet<MedicalNotes>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int appointment_id { get; set; }

        public int doctor_id { get; set; }
        public int patient_id { get; set; }

        [Index("IX_Appointment_Schedule", IsUnique = true)]
        public int schedule_id { get; set; }

        [Required]
        [StringLength(20)]
        public string appointment_status { get; set; } = "pending";

        public DateTime created_at { get; set; } = DateTime.Now;
        public DateTime? updated_at { get; set; }

        [ForeignKey("doctor_id")]
        public virtual Doctor Doctor { get; set; }

        [ForeignKey("patient_id")]
        public virtual Patient Patient { get; set; }

        [ForeignKey("schedule_id")]
        public virtual Schedule Schedule { get; set; }

        public virtual Vital Vital { get; set; }
        public virtual ICollection<MedicalNotes> MedicalNotes { get; set; }
    }
}