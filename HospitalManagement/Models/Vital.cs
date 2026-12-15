using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Models
{
    [Table("Vital")]
    public class Vital
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int vital_id { get; set; }

        [Index("IX_Vital_Appointment", IsUnique = true)]
        public int appointment_id { get; set; }

        [Column(TypeName = "decimal")]
        [Range(0, 300)]
        public decimal? patient_height { get; set; }

        [Column(TypeName = "decimal")]
        [Range(0, 500)]
        public decimal? patient_weight { get; set; }

        [Range(0, 300)]
        public int? patient_blood_pressure_high { get; set; }

        [Range(0, 200)]
        public int? patient_blood_pressure_low { get; set; }

        public DateTime recorded_at { get; set; } = DateTime.Now;

        [ForeignKey("appointment_id")]
        public virtual Appointment Appointment { get; set; }
    }
}