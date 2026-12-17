using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace HospitalManagement.Models
{
    public class HospitalDbContext : DbContext
    {
        public HospitalDbContext() : base("name=HospitalDbContext")
        {
        }

        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<BranchWorkingHours> BranchWorkingHours { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Vital> Vitals { get; set; }
        public DbSet<MedicalNotes> MedicalNotes { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Disable cascade delete globally
            modelBuilder.Conventions.Remove<ManyToManyCascadeDeleteConvention>();
            modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();

            // 2. Explicitly configure Foreign Keys with WillCascadeOnDelete(false)

            // Schedule -> Doctor
            modelBuilder.Entity<Schedule>()
                .HasRequired(s => s.Doctor)
                .WithMany(d => d.Schedules)
                .HasForeignKey(s => s.doctor_id)
                .WillCascadeOnDelete(false);

            // Schedule -> Branch
            modelBuilder.Entity<Schedule>()
                .HasRequired(s => s.Branch)
                .WithMany(b => b.schedules)
                .HasForeignKey(s => s.branch_id)
                .WillCascadeOnDelete(false);

            // BranchWorkingHours -> Branch
            modelBuilder.Entity<BranchWorkingHours>()
                .HasRequired(bw => bw.Branch)
                .WithMany(b => b.working_hours)
                .HasForeignKey(bw => bw.branch_id)
                .WillCascadeOnDelete(false);

            // Appointment -> Doctor
            modelBuilder.Entity<Appointment>()
                .HasRequired(a => a.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(a => a.doctor_id)
                .WillCascadeOnDelete(false);

            // Appointment -> Patient
            modelBuilder.Entity<Appointment>()
                .HasRequired(a => a.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.patient_id)
                .WillCascadeOnDelete(false);

            // Appointment -> Schedule
            modelBuilder.Entity<Appointment>()
                .HasRequired(a => a.Schedule)
                .WithMany(s => s.Appointments)
                .HasForeignKey(a => a.schedule_id)
                .WillCascadeOnDelete(false);

            // MedicalNotes -> Appointment
            modelBuilder.Entity<MedicalNotes>()
                .HasRequired(m => m.Appointment)
                .WithMany(a => a.MedicalNotes)
                .HasForeignKey(m => m.appointment_id)
                .WillCascadeOnDelete(false);

            // MedicalNotes -> Doctor
            modelBuilder.Entity<MedicalNotes>()
                .HasRequired(m => m.Doctor)
                .WithMany()
                .HasForeignKey(m => m.doctor_id)
                .WillCascadeOnDelete(false);

            // Vital -> Appointment (1-to-1, PK=FK)
            modelBuilder.Entity<Vital>()
                .HasRequired(v => v.Appointment)
                .WithOptional(a => a.Vital)
                .WillCascadeOnDelete(false);
        }
    }
}