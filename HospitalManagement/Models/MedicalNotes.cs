using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Models
{
    [Table("MedicalNotes")]
    public class MedicalNotes
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int note_id { get; set; }

        public int appointment_id { get; set; }
        public int doctor_id { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(max)")]
        public string doctor_notes { get; set; }

        public DateTime created_at { get; set; } = DateTime.Now;
        public DateTime? updated_at { get; set; }

        [ForeignKey("appointment_id")]
        public virtual Appointment Appointment { get; set; }

        [ForeignKey("doctor_id")]
        public virtual Doctor Doctor { get; set; }
    }
}